using MiniShop.Domain.Contracts;
using MiniShop.Repository.Contracts;
using MiniShop.Storage.Contracts;

namespace MiniShop.Repository.Implementations;

// Reuse the list-based implementation for all four entity types.
public abstract class Repository<T> : IRepository<T> where T : class, IEntity
{
    private readonly IStorage<T> _storage;
    protected readonly List<T> Items;

    protected Repository(IStorage<T> storage)
    {
        _storage = storage;
        Items = storage.Load();
    }

    public List<T> GetAll()
    {
        return new List<T>(Items);
    }

    public T? FindById(int id)
    {
        return Items.Find(item => item.Id == id);
    }

    public bool Add(T entity)
    {
        if (Items.Exists(item => item.Id == entity.Id))
            return false;

        Items.Add(entity);
        _storage.Save(Items);
        return true;
    }

    public bool Update(T entity)
    {
        int index = Items.FindIndex(item => item.Id == entity.Id);
        if (index == -1)
            return false;

        Items[index] = entity;
        _storage.Save(Items);
        return true;
    }

    public int GetNextId()
    {
        int largestId = 0;
        foreach (T item in Items)
        {
            if (item.Id > largestId)
                largestId = item.Id;
        }
        return largestId + 1;
    }
}
