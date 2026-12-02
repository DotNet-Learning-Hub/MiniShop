using MiniShop.Domain.Contracts;
using MiniShop.Domain.Enums;

namespace MiniShop.Domain.Entities;

public class Order : IEntity
{
    public int Id { get; }
    public int UserId { get; }
    public DateTime CreatedAt { get; }
    public OrderStatus Status { get; private set; }
    private readonly List<OrderItem> _items;

    public List<OrderItem> Items { get { return new List<OrderItem>(_items); } }

    public decimal TotalPrice
    {
        get
        {
            decimal total = 0;
            foreach (OrderItem item in _items)
                total += item.TotalPrice;
            return total;
        }
    }

    public Order(int id, int userId, DateTime createdAt, OrderStatus status, List<OrderItem> items)
    {
        Id = id;
        UserId = userId;
        CreatedAt = createdAt;
        Status = status;
        _items = new List<OrderItem>(items);
    }

    public bool Cancel()
    {
        if (Status != OrderStatus.Placed)
            return false;

        Status = OrderStatus.Cancelled;
        return true;
    }
}
