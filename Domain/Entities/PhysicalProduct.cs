namespace MiniShop.Domain.Entities;

public class PhysicalProduct : Product
{
    public decimal ShippingCost { get; }
    public int Stock { get; private set; }

    public PhysicalProduct(int id, int categoryId, string name, decimal basePrice,
        decimal shippingCost, int stock, bool isActive = true)
        : base(id, categoryId, name, basePrice, isActive)
    {
        ShippingCost = shippingCost;
        Stock = stock;
    }

    public override decimal GetFinalPrice()
    {
        return BasePrice + ShippingCost;
    }

    public override bool CanBuy(int quantity)
    {
        return base.CanBuy(quantity) && Stock >= quantity;
    }

    public override bool Buy(int quantity)
    {
        if (!CanBuy(quantity))
            return false;

        Stock -= quantity;
        return true;
    }

    public bool CanRestock(int quantity)
    {
        return quantity > 0 && quantity <= int.MaxValue - Stock;
    }

    public bool Restock(int quantity)
    {
        if (!CanRestock(quantity))
            return false;

        Stock += quantity;
        return true;
    }
}
