namespace BootcampCLT.Application.Products.Queries;

public sealed record GetProductByIdQuery(int Id);

public sealed class GetProductByIdHandler(IProductReadStore reads)
{
    public ProductResponse? Handle(GetProductByIdQuery query)
    {
        return reads.GetById(query.Id);
    }
}