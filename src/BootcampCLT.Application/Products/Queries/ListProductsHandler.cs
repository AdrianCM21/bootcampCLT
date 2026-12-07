namespace BootcampCLT.Application.Products.Queries;

public sealed record ListProductsQuery;

public sealed class ListProductsHandler(IProductReadStore reads)
{
    public IReadOnlyList<ProductResponse> Handle(ListProductsQuery query)
    {
        return reads.List();
    }
}