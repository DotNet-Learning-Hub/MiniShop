using MiniShop.Domain.Contracts;

namespace MiniShop.Domain.Entities;

public class Category : IEntity
{
    public int Id { get; }
    public string Name { get; private set; }

    public Category(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public void Rename(string name)
    {
        Name = name;
    }
}
