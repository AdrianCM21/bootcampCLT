using BootcampCLT.Application.Products.Commands.CreateProduct;
using BootcampCLT.Domain;
using FluentValidation;

namespace BootcampCLT.Application.Tests;

public sealed class CreateProductHandlerTests
{
    [Fact]
    public async Task Guarda_el_producto_y_devuelve_el_id_asignado()
    {
        var repository = new FakeProductCreator();
        var handler = new CreateProductHandler(repository, new CreateProductValidator());
        var command = new CreateProductCommand("Mouse", null, 25m, 10);

        var result = await handler.Handle(command, CancellationToken.None);

        var saved = Assert.Single(repository.Saved);
        Assert.Equal("Mouse", saved.Name);
        Assert.Equal(25m, saved.Price);
        Assert.Equal(1, saved.Id);
        Assert.Equal(saved.Id, result.Id);
        Assert.Equal(saved.Name, result.Name);
        Assert.Equal(saved.Description, result.Description);
        Assert.Equal(saved.Price, result.Price);
        Assert.Equal(saved.Stock, result.Stock);
    }

    [Theory]
    [InlineData("", 25, "name")]
    [InlineData("Mouse", 0, "price")]
    public async Task No_guarda_un_producto_invalido(string name, int price, string field)
    {
        var repository = new FakeProductCreator();
        var handler = new CreateProductHandler(repository, new CreateProductValidator());
        var command = new CreateProductCommand(name, null, price, 10);

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Contains(exception.Errors, error => error.PropertyName == field);
        Assert.Empty(repository.Saved);
    }

    [Fact]
    public async Task No_guarda_un_producto_con_stock_negativo()
    {
        var repository = new FakeProductCreator();
        var handler = new CreateProductHandler(repository, new CreateProductValidator());
        var command = new CreateProductCommand("Mouse", null, 25m, -1);

        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Empty(repository.Saved);
    }

    private sealed class FakeProductCreator : IProductCreator
    {
        public List<Product> Saved { get; } = [];

        public Product Add(Product product)
        {
            var saved = new Product(
                Saved.Count + 1, product.Name, product.Description, product.Price, product.Stock);

            Saved.Add(saved);
            return saved;
        }
    }
}