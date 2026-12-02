using MiniShop.Domain.Entities;

namespace MiniShop.Repository.Contracts;

public interface IOrderRepository : IRepository<Order>
{
    List<Order> GetByUserId(int userId);
}
