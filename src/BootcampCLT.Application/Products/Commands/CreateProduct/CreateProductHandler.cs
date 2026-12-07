using BootcampCLT.Domain;
using FluentValidation;

namespace BootcampCLT.Application.Products.Commands.CreateProduct;

public sealed class CreateProductHandler(
    IProductCreator repository,
    IValidator<CreateProductCommand> validator)
{
    public async Task<Product> Handle(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var product = new Product(
            0, command.Name, command.Description, command.Price, command.Stock);

        return repository.Add(product);
    }
}