using MiniShop.Common;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Enums;
using MiniShop.Repository.Contracts;
using MiniShop.Services.Contracts;

namespace MiniShop.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;

    public AuthService(IUserRepository users)
    {
        _users = users;
    }

    public Result<User> Login(string username, string password)
    {
        User? user = _users.FindByUsername(username.Trim());
        if (user == null || !user.CheckPassword(password))
            return Result<User>.Failure("Invalid username or password.");

        return Result<User>.Success(user, "Login successful.");
    }

    public Result<User> Register(string username, string fullName, string password)
    {
        username = username.Trim();
        fullName = fullName.Trim();
        if (username.Length < 3 || fullName.Length == 0 || password.Length < 4)
            return Result<User>.Failure("Username: at least 3 characters; name required; password: at least 4 characters.");
        if (_users.FindByUsername(username) != null)
            return Result<User>.Failure("Username already exists.");

        User user = new User(_users.GetNextId(), username, fullName, password, UserRole.Customer);
        if (!_users.Add(user))
            return Result<User>.Failure("User could not be registered.");

        return Result<User>.Success(user, "Registration successful.");
    }

    public Result<User> ChangePassword(User? user, string oldPassword, string newPassword)
    {
        if (user == null)
            return Result<User>.Failure("Please log in first.");
        if (!user.ChangePassword(oldPassword, newPassword))
            return Result<User>.Failure("Incorrect old password or new password is too short.");
        if (!_users.Update(user))
            return Result<User>.Failure("User not found.");

        return Result<User>.Success(user, "Password changed.");
    }
}
