namespace OrderService.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string StockKeepingUnit { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}