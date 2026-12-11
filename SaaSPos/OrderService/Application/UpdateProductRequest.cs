namespace ProductService.ProductService.Application.DTOs;

public sealed class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string StockKeepingUnit { get; set; } = string.Empty;
}