using MiniShop.Domain.Entities;
using MiniShop.Repository.Contracts;
using MiniShop.Storage.Contracts;

namespace MiniShop.Repository.Implementations;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(IStorage<Category> storage) : base(storage)
    {
    }

    public Category? FindByName(string name)
    {
        return Items.Find(category => string.Equals(category.Name, name, StringComparison.OrdinalIgnoreCase));
    }
}
