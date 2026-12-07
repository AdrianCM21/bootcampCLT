using BootcampCLT.Application.Products.Queries;
using BootcampCLT.Domain;

namespace BootcampCLT.Infrastructure;

public sealed class InMemoryProductReadStore(IProductRepository repository)
    : IProductReadStore
{
    public ProductResponse? GetById(int id)
    {
        var product = repository.GetById(id);
        return product is null ? null : ToResponse(product);
    }

    public IReadOnlyList<ProductResponse> List()
    {
        return repository.GetAll().Select(ToResponse).ToArray();
    }

    private static ProductResponse ToResponse(Product product)
    {
        return new ProductResponse(
            product.Id, product.Name, product.Description, product.Price, product.Stock);
    }
}