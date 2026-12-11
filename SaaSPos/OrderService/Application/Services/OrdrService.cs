using MassTransit;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Domain.Entities;
using OrderService.Domain.Events;

namespace OrderService.Application.Services;

public class OrdrService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPublishEndpoint _publishEndpoint;

    public OrdrService(
        IOrderRepository orderRepository,
        IPublishEndpoint publishEndpoint)
    {
        _orderRepository = orderRepository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<OrderDto> CreateAsync(
        CreateOrderRequest request,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            CustomerEmail = request.CustomerEmail,
            CreatedAtUtc = DateTime.UtcNow
        };

        foreach (var item in request.Items)
        {
            var totalPrice = item.UnitPrice * item.Quantity;

            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                TotalPrice = totalPrice
            });
        }

        order.TotalAmount = order.Items.Sum(x => x.TotalPrice);

        await _orderRepository.AddAsync(order,cancellationToken);

        await _orderRepository.SaveChangesAsync(  cancellationToken);

        var orderCreatedEvent = new OrderCreated
        {
            OrderId = order.Id,
            TenantId = order.TenantId,
            CustomerEmail = order.CustomerEmail,
            TotalAmount = order.TotalAmount,
            CreatedAtUtc = order.CreatedAtUtc,

            Items = order.Items.Select(item => new OrderCreatedItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                TotalPrice = item.TotalPrice
            }).ToList()
        };

        await _publishEndpoint.Publish(
            orderCreatedEvent,
            cancellationToken);

        return MapToDto(order);
    }

    public async Task<OrderDto?> GetByIdAsync(
        Guid id,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(
            id,
            tenantId,
            cancellationToken);
        if (order == null)
        {
            return null;
        }
        return MapToDto(order);
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            TenantId = order.TenantId,
            CustomerEmail = order.CustomerEmail,
            TotalAmount = order.TotalAmount,
            CreatedAtUtc = order.CreatedAtUtc,

            Items = order.Items.Select(item => new OrderItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                TotalPrice = item.TotalPrice
            }).ToList()
        };
    }
}