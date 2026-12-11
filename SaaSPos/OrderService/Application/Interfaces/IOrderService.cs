using OrderService.Application.DTOs;

namespace OrderService.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(
        CreateOrderRequest request,
        Guid tenantId,
        CancellationToken cancellationToken);

    Task<OrderDto?> GetByIdAsync(
        Guid id,
        Guid tenantId,
        CancellationToken cancellationToken);
}