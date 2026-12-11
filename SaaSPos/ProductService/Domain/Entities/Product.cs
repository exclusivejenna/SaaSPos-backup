
namespace ProductService.Domain.Entities;
public class Product
{
    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public decimal Price { get; private set; }

    public string StockKeepingUnit { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    private Product()
    {
    }

    public Product(
        Guid tenantId,
        string name,
        string? description,
        decimal price,
        string stockKeepingUnit)
    {
        Id = Guid.NewGuid();
        TenantId = tenantId;
        Name = name;
        Description = description;
        Price = price;
        StockKeepingUnit = stockKeepingUnit;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(
        string name,
        string? description,
        decimal price,
        string stockKeepingUnit)
    {
        Name = name;
        Description = description;
        Price = price;
        StockKeepingUnit = stockKeepingUnit;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}