using MiniShop.Domain.Entities;
using MiniShop.Repository.Contracts;
using MiniShop.Storage.Contracts;

namespace MiniShop.Repository.Implementations;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(IStorage<Order> storage) : base(storage)
    {
    }

    public List<Order> GetByUserId(int userId)
    {
        return Items.FindAll(order => order.UserId == userId);
    }
}
