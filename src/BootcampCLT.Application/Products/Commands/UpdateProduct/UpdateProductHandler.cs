using BootcampCLT.Domain;

namespace BootcampCLT.Application.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    int Id, string Name, string? Description, decimal Price, int Stock);

public sealed class UpdateProductHandler(IProductRepository repository)
{
    public bool Handle(UpdateProductCommand command)
    {
        var product = new Product(
            command.Id, command.Name, command.Description, command.Price, command.Stock);

        return repository.Update(product);
    }
}
