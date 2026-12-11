using Microsoft.AspNetCore.Mvc;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;

namespace OrderService.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var tenantId = GetTenantId();

        var result = await _orderService.CreateAsync(
            request,
            tenantId,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var tenantId = GetTenantId();

        var result = await _orderService.GetByIdAsync(
            id,
            tenantId,
            cancellationToken);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    private Guid GetTenantId()
    {
        if (Request.Headers.TryGetValue(
                "X-Tenant-Id",
                out var tenantHeader) &&
            Guid.TryParse(tenantHeader, out var tenantId))
        {
            return tenantId;
        }

        return Guid.Parse(
            "11111111-1111-1111-1111-111111111111");
    }
}