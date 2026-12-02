using MiniShop.Common;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Models;
using MiniShop.Domain.Enums;
using MiniShop.Repository.Contracts;
using MiniShop.Services.Contracts;

namespace MiniShop.Services;

public class ReportService : IReportService
{
    private readonly IOrderRepository _orders;

    public ReportService(IOrderRepository orders)
    {
        _orders = orders;
    }

    public Result<SalesSummary> GetSalesSummary(User? admin)
    {
        if (admin == null || admin.Role != UserRole.Admin)
            return Result<SalesSummary>.Failure("Admin access required.");

        int placed = 0;
        int cancelled = 0;
        long units = 0;
        decimal sales = 0;
        foreach (Order order in _orders.GetAll())
        {
            if (order.Status == OrderStatus.Cancelled)
            {
                cancelled++;
                continue;
            }
            placed++;
            sales += order.TotalPrice;
            foreach (OrderItem item in order.Items)
                units += item.Quantity;
        }

        SalesSummary summary = new SalesSummary(placed, cancelled, units, sales);
        return Result<SalesSummary>.Success(summary, "Sales summary loaded.");
    }
}
