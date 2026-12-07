namespace BootcampCLT.Domain;

public interface IProductRepository : IProductCreator
{
    IReadOnlyList<Product> GetAll();
    Product? GetById(int id);
    bool Update(Product product);
    bool Delete(int id);
}