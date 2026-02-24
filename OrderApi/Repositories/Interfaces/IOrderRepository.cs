using OrderApi.Models;

namespace OrderApi.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> AddAsync(Order order);
    }
}