using BootcampCLT.Application.Products.Queries;
using BootcampCLT.Application.Products.Commands.CreateProduct;
using BootcampCLT.Application.Products.Commands.DeleteProduct;
using BootcampCLT.Application.Products.Commands.UpdateProduct;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;

namespace BootcampCLT.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<UpdateProductHandler>();
        services.AddScoped<DeleteProductHandler>();
        services.AddScoped<GetProductByIdHandler>();
        services.AddScoped<ListProductsHandler>();
        services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();
        return services;
    }
}