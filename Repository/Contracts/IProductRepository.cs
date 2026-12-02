using MiniShop.Domain.Entities;

namespace MiniShop.Repository.Contracts;

public interface IProductRepository : IRepository<Product>
{
    List<Product> Search(string name, int categoryId, bool activeOnly);
}
