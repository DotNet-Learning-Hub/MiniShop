using MiniShop.Storage.Contracts;

namespace MiniShop.Storage.Implementations;

public class InMemoryStorage<T> : IStorage<T>
{
    private List<T> _items;
    public InMemoryStorage() : this(new List<T>())
    {
    }
    public InMemoryStorage(List<T> initialItems)
    {
        _items = new List<T>(initialItems);
    }
    public List<T> Load()
    {
        return new List<T>(_items);
    }
    public void Save(List<T> items)
    {
        _items = new List<T>(items);
    }
}
