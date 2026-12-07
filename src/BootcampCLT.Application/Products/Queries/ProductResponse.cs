namespace BootcampCLT.Application.Products.Queries;

public sealed record ProductResponse(
    int Id, string Name, string? Description, decimal Price, int Stock);