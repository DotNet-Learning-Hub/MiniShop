using MiniShop.Common;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Enums;
using MiniShop.Repository.Contracts;
using MiniShop.Services.Contracts;

namespace MiniShop.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;

    public UserService(IUserRepository users)
    {
        _users = users;
    }

    public Result<List<User>> GetAll(User? admin)
    {
        if (admin == null || admin.Role != UserRole.Admin)
            return Result<List<User>>.Failure("Admin access required.");

        return Result<List<User>>.Success(_users.GetAll(), "Users loaded.");
    }
}
