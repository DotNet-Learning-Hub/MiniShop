using MiniShop.Domain.Entities;
using MiniShop.Repository.Contracts;
using MiniShop.Storage.Contracts;

namespace MiniShop.Repository.Implementations;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(IStorage<User> storage) : base(storage)
    {
    }

    public User? FindByUsername(string username)
    {
        return Items.Find(user => string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase));
    }
}
