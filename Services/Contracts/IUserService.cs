using MiniShop.Common;
using MiniShop.Domain.Entities;

namespace MiniShop.Services.Contracts;

public interface IUserService
{
    Result<List<User>> GetAll(User? admin);
}
