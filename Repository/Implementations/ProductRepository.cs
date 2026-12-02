using MiniShop.Domain.Entities;
using MiniShop.Repository.Contracts;
using MiniShop.Storage.Contracts;

namespace MiniShop.Repository.Implementations;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(IStorage<Product> storage) : base(storage)
    {
    }

    public List<Product> Search(string name, int categoryId, bool activeOnly)
    {
        return Items.FindAll(product =>
            product.Name.Contains(name, StringComparison.OrdinalIgnoreCase) &&
            (categoryId == 0 || product.CategoryId == categoryId) &&
            (!activeOnly || product.IsActive));
    }
}
