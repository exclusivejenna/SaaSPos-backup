namespace OrderService.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }

    public Guid TenantId { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}