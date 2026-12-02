namespace MiniShop.Domain.Entities;

public class DigitalProduct : Product
{
    public int DiscountPercent { get; }

    public DigitalProduct(int id, int categoryId, string name, decimal basePrice,
        int discountPercent, bool isActive = true)
        : base(id, categoryId, name, basePrice, isActive)
    {
        DiscountPercent = discountPercent;
    }

    public override decimal GetFinalPrice()
    {
        return Math.Round(BasePrice * (100 - DiscountPercent) / 100, 2);
    }
}
