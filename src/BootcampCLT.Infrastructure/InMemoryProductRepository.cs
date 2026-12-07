using BootcampCLT.Domain;

namespace BootcampCLT.Infrastructure;

public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly object _lock = new();
    private readonly Dictionary<int, Product> _products = new()
    {
        [1] = new(1, "Notebook", "Notebook para desarrollo", 1200.00m, 10),
        [2] = new(2, "Mouse", "Mouse inalámbrico", 25.50m, 30)
    };

    private int _nextId = 2;

    public IReadOnlyList<Product> GetAll()
    {
        lock (_lock)
        {
            return _products.Values.ToArray();
        }
    }

    public Product? GetById(int id)
    {
        lock (_lock)
        {
            return _products.GetValueOrDefault(id);
        }
    }

    public Product Add(Product product)
    {
        lock (_lock)
        {
            var saved = new Product(
                ++_nextId, product.Name, product.Description, product.Price, product.Stock);

            _products.Add(saved.Id, saved);
            return saved;
        }
    }

    public bool Update(Product product)
    {
        lock (_lock)
        {
            if (!_products.ContainsKey(product.Id))
                return false;

            _products[product.Id] = product;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            return _products.Remove(id);
        }
    }
}