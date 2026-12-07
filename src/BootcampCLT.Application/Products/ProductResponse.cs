using BootcampCLT.Domain;

namespace BootcampCLT.Application.Products;

public sealed record ProductResponse(
    int Id, string Name, string? Description, decimal Price, int Stock)
{
    public static ProductResponse FromProduct(Product product)
    {
        return new ProductResponse(
            product.Id, product.Name, product.Description, product.Price, product.Stock);
    }
}
