using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderWorker.Data;
using OrderWorker.Models;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var services = new ServiceCollection();

services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

var serviceProvider = services.BuildServiceProvider();

var factory = new ConnectionFactory()
{
    HostName = "localhost"
};

using var connection = factory.CreateConnection();
using var channel = connection.CreateModel();

channel.QueueDeclare(
    queue: "order-processing-queue",
    durable: true,
    exclusive: false,
    autoDelete: false,
    arguments: null);

channel.BasicQos(0, 1, false);

var consumer = new EventingBasicConsumer(channel);

consumer.Received += async (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);

    Console.WriteLine($"Received: {message}");

    var order = JsonSerializer.Deserialize<Order>(message);

    try
    {
        // Send Email
        await SendEmail(order);

        // Update DB
        using (var scope = serviceProvider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var existingOrder = await db.Orders.FindAsync(order.OrderId);
            if (existingOrder != null)
            {
                existingOrder.Status = "Processed";
                await db.SaveChangesAsync();
            }
        }

        channel.BasicAck(ea.DeliveryTag, false);

        Console.WriteLine($"Order {order.OrderId} processed successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        // No ACK → message stays
    }
};

channel.BasicConsume(
    queue: "order-processing-queue",
    autoAck: false,
    consumer: consumer);

Console.WriteLine("Worker started. Listening for messages...");
await Task.Delay(Timeout.Infinite);


async Task SendEmail(Order order)
{
    var emailSection = configuration.GetSection("EmailSettings");

    var host = emailSection["Host"];
    var port = int.Parse(emailSection["Port"]);
    var username = emailSection["Username"];
    var password = emailSection["Password"];

    var fromAddress = new MailAddress(username);
    var toAddress = new MailAddress(order.CustomerEmail);

    

    string subject = $"Order Confirmation - #{order.OrderId}";
    string body = $@"
Hello,

Your order for {order.ProductName}
Quantity: {order.Quantity}
Price: ₹{order.Price}

Thank you.
";

    var smtp = new SmtpClient
    {
        Host = host,
        Port = port,
        EnableSsl = true,
        Credentials = new NetworkCredential(username, password)
    };

    using var message = new MailMessage(fromAddress, toAddress)
    {
        Subject = subject,
        Body = body
    };

    await smtp.SendMailAsync(message);
}