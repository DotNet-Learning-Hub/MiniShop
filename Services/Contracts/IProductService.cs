using MiniShop.Common;
using MiniShop.Domain.Entities;

namespace MiniShop.Services.Contracts;

public interface IProductService
{
    Result<List<Product>> Search(User? user, string name, int categoryId);
    Result<Product> AddPhysical(User? admin, int categoryId, string name, decimal price, decimal shipping, int stock);
    Result<Product> AddDigital(User? admin, int categoryId, string name, decimal price, int discount);
    Result<Product> ChangePrice(User? admin, int id, decimal price);
    Result<Product> SetActive(User? admin, int id, bool isActive);
    Result<PhysicalProduct> Restock(User? admin, int id, int quantity);
}
