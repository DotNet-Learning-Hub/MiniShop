using MiniShop.Common;
using MiniShop.Domain.Entities;

namespace MiniShop.Services.Contracts;

public interface ICategoryService
{
    Result<List<Category>> GetAll();
    Result<Category> Add(User? admin, string name);
    Result<Category> Rename(User? admin, int id, string name);
}
