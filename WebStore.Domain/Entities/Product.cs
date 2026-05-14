using WebStore.Domain.Resources;

namespace WebStore.Domain.Entities;

public sealed class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }

    private Product() { }

    public static Product Create(string name, string description, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(ProductDomainMessages.NameRequired);

        if (price <= 0)
            throw new ArgumentNullException(ProductDomainMessages.InvalidPrice);

        if (stockQuantity < 0)
            throw new InvalidOperationException(ProductDomainMessages.InvalidStock);

        return new Product
        {
            Name = name,
            Description = description,
            Price = price,
            StockQuantity = stockQuantity,
        };
    }

    public static void SetId(Product product, int id)
    {
        if (product == null)
            throw new ArgumentNullException(ProductDomainMessages.EmptyProduct);

        if (id < 0)
            throw new InvalidOperationException(ProductDomainMessages.NegativeId);

        product.Id = id;
    }

    public static void UpdatePrice(Product product, decimal newPrice)
    {
        if (product == null)
            throw new ArgumentNullException(ProductDomainMessages.EmptyProduct);

        if (newPrice <= 0)
            throw new InvalidOperationException(ProductDomainMessages.InvalidPrice);

        product.Price = newPrice;
    }

    public static void ReduceStock(Product product, int quantity)
    {
        if (product == null)
            throw new ArgumentNullException(ProductDomainMessages.EmptyProduct);

        if (quantity <= 0)
            throw new InvalidOperationException(ProductDomainMessages.NegativeQuantity);

        if (product.StockQuantity < quantity)
            throw new InvalidOperationException(ProductDomainMessages.OutOfStock);

        product.StockQuantity -= quantity;
    }

    public static void AddStock(Product product,  int quantity)
    {
        if (product == null)
            throw new ArgumentNullException(ProductDomainMessages.EmptyProduct);

        if (quantity <= 0)
            throw new ArgumentNullException(ProductDomainMessages.NegativeQuantity);

        product.StockQuantity += quantity;
    }
}
