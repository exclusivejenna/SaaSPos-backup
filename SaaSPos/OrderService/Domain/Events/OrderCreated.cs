namespace OrderService.Domain.Events;

public record OrderCreated
{
    public Guid OrderId { get; init; }

    public Guid TenantId { get; init; }

    public string CustomerEmail { get; init; } = string.Empty;

    public decimal TotalAmount { get; init; }

    public DateTime CreatedAtUtc { get; init; }

    public List<OrderCreatedItem> Items { get; init; } = new();
}

public record OrderCreatedItem
{
    public Guid ProductId { get; init; }

    public string ProductName { get; init; } = string.Empty;

    public decimal UnitPrice { get; init; }

    public int Quantity { get; init; }

    public decimal TotalPrice { get; init; }
}