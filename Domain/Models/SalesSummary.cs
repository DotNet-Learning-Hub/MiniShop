namespace MiniShop.Domain.Models;

public class SalesSummary
{
    public int PlacedOrders { get; }
    public int CancelledOrders { get; }
    public long UnitsSold { get; }
    public decimal TotalSales { get; }

    public SalesSummary(int placedOrders, int cancelledOrders, long unitsSold, decimal totalSales)
    {
        PlacedOrders = placedOrders;
        CancelledOrders = cancelledOrders;
        UnitsSold = unitsSold;
        TotalSales = totalSales;
    }
}
