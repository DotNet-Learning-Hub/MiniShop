using MiniShop.Common;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Enums;
using MiniShop.Repository.Contracts;
using MiniShop.Services.Contracts;

namespace MiniShop.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;

    public ProductService(IProductRepository products, ICategoryRepository categories)
    {
        _products = products;
        _categories = categories;
    }

    public Result<List<Product>> Search(User? user, string name, int categoryId)
    {
        if (user == null)
            return Result<List<Product>>.Failure("Please log in first.");
        if (categoryId != 0 && _categories.FindById(categoryId) == null)
            return Result<List<Product>>.Failure("Category not found.");

        bool activeOnly = user.Role != UserRole.Admin;
        List<Product> products = _products.Search(name.Trim(), categoryId, activeOnly);
        return Result<List<Product>>.Success(products, "Products loaded.");
    }

    public Result<Product> AddPhysical(User? admin, int categoryId, string name, decimal price, decimal shipping, int stock)
    {
        if (admin == null || admin.Role != UserRole.Admin)
            return Result<Product>.Failure("Admin access required.");
        if (_categories.FindById(categoryId) == null)
            return Result<Product>.Failure("Category not found.");
        if (string.IsNullOrWhiteSpace(name) || price <= 0 || price > 1000000000000m || shipping < 0 || shipping > 1000000000000m || stock < 0)
            return Result<Product>.Failure("Invalid name, price, shipping cost or stock.");

        Product product = new PhysicalProduct(_products.GetNextId(), categoryId, name.Trim(), price, shipping, stock);
        if (!_products.Add(product))
            return Result<Product>.Failure("Product could not be added.");
        return Result<Product>.Success(product, "Physical product added.");
    }

    public Result<Product> AddDigital(User? admin, int categoryId, string name, decimal price, int discount)
    {
        if (admin == null || admin.Role != UserRole.Admin)
            return Result<Product>.Failure("Admin access required.");
        if (_categories.FindById(categoryId) == null)
            return Result<Product>.Failure("Category not found.");
        if (string.IsNullOrWhiteSpace(name) || price <= 0 || price > 1000000000000m || discount < 0 || discount > 100)
            return Result<Product>.Failure("Invalid name, price or discount.");

        Product product = new DigitalProduct(_products.GetNextId(), categoryId, name.Trim(), price, discount);
        if (!_products.Add(product))
            return Result<Product>.Failure("Product could not be added.");
        return Result<Product>.Success(product, "Digital product added.");
    }

    public Result<Product> ChangePrice(User? admin, int id, decimal price)
    {
        if (admin == null || admin.Role != UserRole.Admin)
            return Result<Product>.Failure("Admin access required.");
        if (price <= 0 || price > 1000000000000m)
            return Result<Product>.Failure("Price must be positive and at most 1 trillion.");
        Product? product = _products.FindById(id);
        if (product == null)
            return Result<Product>.Failure("Product not found.");

        product.ChangePrice(price);
        if (!_products.Update(product))
            return Result<Product>.Failure("Product not found.");
        return Result<Product>.Success(product, "Price updated.");
    }

    public Result<Product> SetActive(User? admin, int id, bool isActive)
    {
        if (admin == null || admin.Role != UserRole.Admin)
            return Result<Product>.Failure("Admin access required.");
        Product? product = _products.FindById(id);
        if (product == null)
            return Result<Product>.Failure("Product not found.");

        product.SetActive(isActive);
        if (!_products.Update(product))
            return Result<Product>.Failure("Product not found.");
        return Result<Product>.Success(product, isActive ? "Product activated." : "Product deactivated.");
    }

    public Result<PhysicalProduct> Restock(User? admin, int id, int quantity)
    {
        if (admin == null || admin.Role != UserRole.Admin)
            return Result<PhysicalProduct>.Failure("Admin access required.");
        if (_products.FindById(id) is not PhysicalProduct product)
            return Result<PhysicalProduct>.Failure("Physical product not found.");
        if (!product.Restock(quantity))
            return Result<PhysicalProduct>.Failure("Invalid stock quantity.");
        if (!_products.Update(product))
            return Result<PhysicalProduct>.Failure("Product not found.");
        return Result<PhysicalProduct>.Success(product, "Stock updated.");
    }
}
