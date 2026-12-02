using MiniShop.Common;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Models;

namespace MiniShop.Services.Contracts;

public interface IOrderService
{
    Result<Order> Checkout(User? customer, List<CartItem> cart);
    Result<Order> Cancel(User? user, int orderId);
    Result<List<Order>> GetMyOrders(User? customer);
    Result<List<Order>> GetAll(User? admin);
}
