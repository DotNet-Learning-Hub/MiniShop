namespace MiniShop.Domain.Models;

// A temporary request from the customer, not a persisted entity.
public class CartItem
{
    public int ProductId { get; }
    public int Quantity { get; }

    public CartItem(int productId, int quantity)
    {
        ProductId = productId;
        Quantity = quantity;
    }
}
