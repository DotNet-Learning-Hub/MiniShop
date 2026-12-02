using MiniShop.Domain.Contracts;

namespace MiniShop.Domain.Entities;

public abstract class Product : IEntity
{
    public int Id { get; }
    public int CategoryId { get; }
    public string Name { get; }
    public decimal BasePrice { get; private set; }
    public bool IsActive { get; private set; }

    protected Product(int id, int categoryId, string name, decimal basePrice, bool isActive)
    {
        Id = id;
        CategoryId = categoryId;
        Name = name;
        BasePrice = basePrice;
        IsActive = isActive;
    }

    public abstract decimal GetFinalPrice();

    public virtual bool CanBuy(int quantity)
    {
        return IsActive && quantity > 0;
    }

    public virtual bool Buy(int quantity)
    {
        return CanBuy(quantity);
    }

    public void ChangePrice(decimal price)
    {
        BasePrice = price;
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }
}
