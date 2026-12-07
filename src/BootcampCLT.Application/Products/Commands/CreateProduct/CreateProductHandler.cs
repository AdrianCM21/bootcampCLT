using BootcampCLT.Domain;
using FluentValidation;

namespace BootcampCLT.Application.Products.Commands.CreateProduct;

public sealed class CreateProductHandler(
    IProductCreator repository,
    IValidator<CreateProductCommand> validator)
{
    public async Task<ProductResponse> Handle(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken);

        var product = new Product(
            0, command.Name, command.Description, command.Price, command.Stock);

        var savedProduct = repository.Add(product);
        return ProductResponse.FromProduct(savedProduct);
    }
}