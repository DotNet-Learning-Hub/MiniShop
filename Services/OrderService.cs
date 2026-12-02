using MiniShop.Common;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Models;
using MiniShop.Domain.Enums;
using MiniShop.Repository.Contracts;
using MiniShop.Services.Contracts;

namespace MiniShop.Services;

public class OrderService : IOrderService
{
    private readonly IProductRepository _products;
    private readonly IOrderRepository _orders;

    public OrderService(IProductRepository products, IOrderRepository orders)
    {
        _products = products;
        _orders = orders;
    }

    public Result<Order> Checkout(User? customer, List<CartItem> cart)
    {
        if (customer == null || customer.Role != UserRole.Customer)
            return Result<Order>.Failure("Customer access required.");
        if (cart.Count == 0)
            return Result<Order>.Failure("Your cart is empty.");

        List<OrderItem> lines = new List<OrderItem>();
        List<PhysicalProduct> physicalProducts = new List<PhysicalProduct>();

        // Phase 1: validate every item BEFORE changing stock.
        foreach (CartItem item in cart)
        {
            if (lines.Exists(line => line.ProductId == item.ProductId))
                return Result<Order>.Failure("A product appears more than once in the cart.");
            Product? product = _products.FindById(item.ProductId);
            if (product == null)
                return Result<Order>.Failure("Product not found: " + item.ProductId);
            if (!product.CanBuy(item.Quantity))
                return Result<Order>.Failure("Invalid quantity, inactive product or insufficient stock: " + product.Name);

            lines.Add(new OrderItem(product.Id, product.Name, item.Quantity, product.GetFinalPrice()));
            if (product is PhysicalProduct physical)
                physicalProducts.Add(physical);
        }

        Order order = new Order(_orders.GetNextId(), customer.Id, DateTime.Now, OrderStatus.Placed, lines);

        // Phase 2: update validated stock, then save the order.
        // A real multi-user shop needs a database transaction here.
        foreach (PhysicalProduct product in physicalProducts)
        {
            OrderItem? line = lines.Find(item => item.ProductId == product.Id);
            if (line == null || !product.Buy(line.Quantity) || !_products.Update(product))
                return Result<Order>.Failure("Stock update failed.");
        }
        if (!_orders.Add(order))
            return Result<Order>.Failure("Order could not be saved.");

        return Result<Order>.Success(order, "Order placed successfully.");
    }

    public Result<Order> Cancel(User? user, int orderId)
    {
        if (user == null)
            return Result<Order>.Failure("Please log in first.");
        Order? order = _orders.FindById(orderId);
        if (order == null || (user.Role != UserRole.Admin && order.UserId != user.Id))
            return Result<Order>.Failure("Order not found or access denied.");
        if (order.Status != OrderStatus.Placed)
            return Result<Order>.Failure("Order is already cancelled.");

        // Check all products before restoring any stock.
        List<PhysicalProduct> physicalProducts = new List<PhysicalProduct>();
        foreach (OrderItem line in order.Items)
        {
            Product? product = _products.FindById(line.ProductId);
            if (product == null)
                return Result<Order>.Failure("Order product no longer exists.");
            if (product is PhysicalProduct physical)
            {
                if (!physical.CanRestock(line.Quantity))
                    return Result<Order>.Failure("Stock cannot be restored.");
                physicalProducts.Add(physical);
            }
        }

        foreach (PhysicalProduct product in physicalProducts)
        {
            OrderItem? line = order.Items.Find(item => item.ProductId == product.Id);
            if (line == null || !product.Restock(line.Quantity) || !_products.Update(product))
                return Result<Order>.Failure("Stock restore failed.");
        }
        if (!order.Cancel() || !_orders.Update(order))
            return Result<Order>.Failure("Order cancellation failed.");
        return Result<Order>.Success(order, "Order cancelled and physical stock restored.");
    }

    public Result<List<Order>> GetMyOrders(User? customer)
    {
        if (customer == null || customer.Role != UserRole.Customer)
            return Result<List<Order>>.Failure("Customer access required.");
        return Result<List<Order>>.Success(_orders.GetByUserId(customer.Id), "Orders loaded.");
    }

    public Result<List<Order>> GetAll(User? admin)
    {
        if (admin == null || admin.Role != UserRole.Admin)
            return Result<List<Order>>.Failure("Admin access required.");
        return Result<List<Order>>.Success(_orders.GetAll(), "Orders loaded.");
    }
}
