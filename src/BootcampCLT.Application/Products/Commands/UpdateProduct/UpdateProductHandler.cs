using BootcampCLT.Domain;
using FluentValidation;

namespace BootcampCLT.Application.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    int Id, string Name, string? Description, decimal Price, int Stock);

public sealed class UpdateProductHandler(
    IProductRepository repository,
    IValidator<UpdateProductCommand> validator)
{
    public async Task<bool> Handle(
        UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var product = new Product(
            command.Id, command.Name, command.Description, command.Price, command.Stock);

        return repository.Update(product);
    }
}
