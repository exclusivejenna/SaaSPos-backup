
using Microsoft.AspNetCore.Mvc;
using TenantManagement.DTOs;
using TenantManagement.Services;

namespace TenantManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TenantsController : ControllerBase
{
    private readonly ITenantService _tenantService;

    public TenantsController(ITenantService tenantService)
    {
        _tenantService = tenantService;
    }

    // POST: api/tenants
    // CREATE NEW TENANT
    [HttpPost]
    public async Task<IActionResult> CreateTenant(
        [FromBody] CreateTenantRequest request)
    {
        var tenant = await _tenantService.CreateTenantAsync(request);

        return CreatedAtAction(
            nameof(GetTenant),
            new { id = tenant.Id },
            tenant);
    }

    // GET: api/tenants/{id}
    // GET SPECIFIC TENANT
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTenant(Guid id)
    {
        var tenant = await _tenantService.GetTenantByIdAsync(id);

        if (tenant == null)
        {
            return NotFound(new
            {
                message = "Tenant not found."
            });
        }

        return Ok(tenant);
    }

    // PATCH: api/tenants/{id}/status
    // ACTIVATE OR DEACTIVATE TENANT
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateTenantStatus(
        Guid id,
        [FromBody] UpdateTenantStatusRequest request)
    {
        var updated = await _tenantService.UpdateTenantStatusAsync(
            id,
            request.IsActive);

        if (!updated)
        {
            return NotFound(new
            {
                message = "Tenant not found."
            });
        }

        return Ok(new
        {
            tenantId = id,
            isActive = request.IsActive,
            message = request.IsActive
                ? "Tenant activated successfully."
                : "Tenant deactivated successfully."
        });
    }
}
