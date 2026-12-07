using BootcampCLT.Application.Products.Commands.CreateProduct;
using BootcampCLT.Domain;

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
        Assert.Equal(1, result.Id);
        Assert.Same(saved, result);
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