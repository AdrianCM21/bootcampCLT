using FluentValidation;

namespace BootcampCLT.Application.Products.Commands.CreateProduct;

public sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("El nombre del producto es obligatorio.")
            .OverridePropertyName("name");

        RuleFor(command => command.Price)
            .GreaterThan(0m)
            .WithMessage("El precio debe ser mayor que cero.")
            .OverridePropertyName("price");
    }
}