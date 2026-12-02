using MiniShop.Domain.Entities;
using MiniShop.Storage.Contracts;

namespace MiniShop.Storage.Implementations;

// Product is abstract. Store each concrete type in its own JSON file.
// The repository sees a single collection of Product objects.
public class ProductFileStorage : IStorage<Product>
{
    private readonly IStorage<PhysicalProduct> _physicalStorage;
    private readonly IStorage<DigitalProduct> _digitalStorage;

    public ProductFileStorage(IStorage<PhysicalProduct> physicalStorage,
        IStorage<DigitalProduct> digitalStorage)
    {
        _physicalStorage = physicalStorage;
        _digitalStorage = digitalStorage;
    }

    public List<Product> Load()
    {
        List<Product> products = new List<Product>();
        foreach (PhysicalProduct product in _physicalStorage.Load())
            products.Add(product);
        foreach (DigitalProduct product in _digitalStorage.Load())
            products.Add(product);
        return products;
    }

    public void Save(List<Product> items)
    {
        List<PhysicalProduct> physical = new List<PhysicalProduct>();
        List<DigitalProduct> digital = new List<DigitalProduct>();

        foreach (Product product in items)
        {
            if (product is PhysicalProduct physicalProduct)
                physical.Add(physicalProduct);
            else if (product is DigitalProduct digitalProduct)
                digital.Add(digitalProduct);
        }

        _physicalStorage.Save(physical);
        _digitalStorage.Save(digital);
    }
}
