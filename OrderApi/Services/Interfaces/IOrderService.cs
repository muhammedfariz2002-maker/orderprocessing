using OrderApi.DTOs;
using OrderApi.Models;

namespace OrderApi.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(CreateOrderDto dto);
    }
}