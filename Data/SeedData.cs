using MiniShop.Domain.Entities;
using MiniShop.Domain.Enums;

namespace MiniShop.Data;

public static class SeedData
{
    public static List<User> CreateUsers()
    {
        return new List<User>
        {
            new User(1, "admin", "Store Manager", "1234", UserRole.Admin),
            new User(2, "ali", "Ali Ahmadi", "1234", UserRole.Customer),
            new User(3, "sara", "Sara Moradi", "1234", UserRole.Customer)
        };
    }

    public static List<Category> CreateCategories()
    {
        return new List<Category>
        {
            new Category(1, "Computer accessories"),
            new Category(2, "Online courses"),
            new Category(3, "Books")
        };
    }

    public static List<PhysicalProduct> CreatePhysicalProducts()
    {
        return new List<PhysicalProduct>
        {
            new PhysicalProduct(1, 1, "Keyboard", 800000, 50000, 4),
            new PhysicalProduct(2, 1, "Mouse", 350000, 30000, 8),
            new PhysicalProduct(4, 3, "Clean Code", 450000, 40000, 6)
        };
    }

    public static List<DigitalProduct> CreateDigitalProducts()
    {
        return new List<DigitalProduct>
        {
            new DigitalProduct(3, 2, "C# Course", 600000, 10),
            new DigitalProduct(5, 2, "SQL Course", 400000, 15)
        };
    }

    public static List<Product> CreateProducts()
    {
        List<Product> products = new List<Product>();
        foreach (PhysicalProduct product in CreatePhysicalProducts())
            products.Add(product);
        foreach (DigitalProduct product in CreateDigitalProducts())
            products.Add(product);
        return products;
    }
}
