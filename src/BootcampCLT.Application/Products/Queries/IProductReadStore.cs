namespace BootcampCLT.Application.Products.Queries;

public interface IProductReadStore
{
    ProductResponse? GetById(int id);
    IReadOnlyList<ProductResponse> List();
}