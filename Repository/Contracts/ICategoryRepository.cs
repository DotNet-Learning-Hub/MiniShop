using MiniShop.Domain.Entities;

namespace MiniShop.Repository.Contracts;

public interface ICategoryRepository : IRepository<Category>
{
    Category? FindByName(string name);
}
