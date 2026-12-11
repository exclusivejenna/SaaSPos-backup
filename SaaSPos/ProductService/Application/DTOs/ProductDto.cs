namespace ProductService.Application.DTOs;

public sealed record ProductDto(
    Guid Id,
    Guid TenantId,
    string Name,
    string? Description,
    decimal Price,
    string StockKeepingUnit,
    bool IsActive,
    DateTime CreatedAtUtc);