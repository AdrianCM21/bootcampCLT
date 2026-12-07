using BootcampCLT.Application.Products;
using BootcampCLT.Application.Products.Queries;
using BootcampCLT.Domain;

namespace BootcampCLT.Infrastructure;

public sealed class InMemoryProductReadStore(IProductRepository repository)
    : IProductReadStore
{
    public ProductResponse? GetById(int id)
    {
        var product = repository.GetById(id);
        return product is null ? null : ProductResponse.FromProduct(product);
    }

    public IReadOnlyList<ProductResponse> List()
    {
        return repository.GetAll().Select(ProductResponse.FromProduct).ToArray();
    }
}