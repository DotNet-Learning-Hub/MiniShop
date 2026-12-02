using System.Text.Json;
using MiniShop.Storage.Contracts;

namespace MiniShop.Storage.Implementations;

public class FileStorage<T> : IStorage<T>
{
    private readonly string _path;
    private readonly JsonSerializerOptions _options = new JsonSerializerOptions { WriteIndented = true };
    public FileStorage(string path) : this(path, new List<T>())
    {
    }
    public FileStorage(string path, List<T> initialItems)
    {
        _path = path;
        if (!File.Exists(_path))
            Save(initialItems);
    }
    public List<T> Load()
    {
        string json = File.ReadAllText(_path);
        return JsonSerializer.Deserialize<List<T>>(json, _options) ?? new List<T>();
    }
    public void Save(List<T> items)
    {
        string json = JsonSerializer.Serialize(items, _options);
        File.WriteAllText(_path, json);
    }
}
