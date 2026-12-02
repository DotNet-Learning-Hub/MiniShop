using MiniShop.Common;
using MiniShop.Domain.Entities;

namespace MiniShop.Services.Contracts;

public interface IAuthService
{
    Result<User> Login(string username, string password);
    Result<User> Register(string username, string fullName, string password);
    Result<User> ChangePassword(User? user, string oldPassword, string newPassword);
}
