using OrderApi.DTOs;
using OrderApi.Messaging.Interfaces;
using OrderApi.Models;
using OrderApi.Repositories.Interfaces;
using OrderApi.Services.Interfaces;

namespace OrderApi.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IMessagePublisher _publisher;

        public OrderService(IOrderRepository repository, IMessagePublisher publisher)
        {
            _repository = repository;
            _publisher = publisher;
        }

        public async Task<Order> CreateOrderAsync(CreateOrderDto dto)
        {
            var order = new Order
            {
                CustomerEmail = dto.CustomerEmail,
                ProductName = dto.ProductName,
                Quantity = dto.Quantity,
                Price = dto.Price,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            var savedOrder = await _repository.AddAsync(order);

            var message = System.Text.Json.JsonSerializer.Serialize(savedOrder);

            _publisher.Publish(message);

            return savedOrder;
        }
    }
}