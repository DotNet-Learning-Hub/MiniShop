namespace MiniShop.Storage.Contracts;

// This contract is for small collections in memory or JSON files.
public interface IStorage<T>
{
    List<T> Load();
    void Save(List<T> items);
}
