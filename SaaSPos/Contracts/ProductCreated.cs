namespace Contracts;

public class ProductCreated
{

    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string StockKeepingUnit { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public DateTime CreatedAtUtc { get; init; }
}
