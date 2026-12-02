namespace MiniShop.Domain.Entities;

// An order line belongs to an Order, not to a separate repository.
// It stores a snapshot of the product name and unit price at checkout.
public class OrderItem
{
    public int ProductId { get; }
    public string ProductName { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }
    public decimal TotalPrice { get { return UnitPrice * Quantity; } }

    public OrderItem(int productId, string productName, int quantity, decimal unitPrice)
    {
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}
