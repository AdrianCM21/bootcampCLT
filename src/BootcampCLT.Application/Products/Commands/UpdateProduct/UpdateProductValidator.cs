using FluentValidation;

namespace BootcampCLT.Application.Products.Commands.UpdateProduct;

public sealed class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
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
