using MiniShop.Domain.Contracts;
using MiniShop.Domain.Enums;

namespace MiniShop.Domain.Entities;

public class User : IEntity
{
    public int Id { get; }
    public string Username { get; }
    public string FullName { get; }
    public string Password { get; private set; }
    public UserRole Role { get; }

    // Plain-text passwords are for this local educational demo ONLY.
    public User(int id, string username, string fullName, string password, UserRole role)
    {
        Id = id;
        Username = username;
        FullName = fullName;
        Password = password;
        Role = role;
    }

    public bool CheckPassword(string password)
    {
        return Password == password;
    }

    public bool ChangePassword(string oldPassword, string newPassword)
    {
        if (!CheckPassword(oldPassword) || newPassword.Length < 4)
            return false;

        Password = newPassword;
        return true;
    }
}
