namespace BootcampCLT.Domain;

public sealed class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    public Product(int id, string name, string? description, decimal price, int stock)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

        if (stock < 0)
            throw new DomainException("El stock disponible no puede ser negativo.");

        Id = id;
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
    }
}