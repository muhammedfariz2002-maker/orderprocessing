namespace OrderApi.DTOs
{
    public class CreateOrderDto
    {
        public string CustomerEmail { get; set; }

        public string ProductName { get; set; }

        public int Quantity { get; set; }

        public int Price { get; set; }
    }
}