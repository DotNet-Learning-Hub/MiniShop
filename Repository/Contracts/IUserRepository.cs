using MiniShop.Domain.Entities;

namespace MiniShop.Repository.Contracts;

public interface IUserRepository : IRepository<User>
{
    User? FindByUsername(string username);
}
