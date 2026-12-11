namespace OrderService.Application.DTOs;

public class CreateOrderRequest
{
    public string CustomerEmail { get; set; } = string.Empty;

    public List<CreateOrderItemRequest> Items { get; set; } = new();
}