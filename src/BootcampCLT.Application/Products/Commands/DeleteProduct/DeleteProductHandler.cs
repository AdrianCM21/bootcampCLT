using BootcampCLT.Domain;

namespace BootcampCLT.Application.Products.Commands.DeleteProduct;

public sealed record DeleteProductCommand(int Id);

public sealed class DeleteProductHandler(IProductRepository repository)
{
    public bool Handle(DeleteProductCommand command)
    {
        return repository.Delete(command.Id);
    }
}
