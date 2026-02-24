using System;

namespace OrderApi.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public string CustomerEmail { get; set; }

        public string ProductName { get; set; }

        public int Quantity { get; set; }

        public int Price { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}