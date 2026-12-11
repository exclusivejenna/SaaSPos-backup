using SaaSPos.Common.MultiTenancy;

namespace ProductService.Middleware;

public sealed class TenantMiddleware
{
    private const string TenantHeader = "X-Tenant-Id";

    private readonly RequestDelegate _next;
    private readonly IWebHostEnvironment _environment;

    public TenantMiddleware(
        RequestDelegate next,
        IWebHostEnvironment environment)
    {
        _next = next;
        _environment = environment;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ITenantContext tenantContext)
    {
        Guid tenantId;

        // Development environment:
        // If X-Tenant-Id is not supplied,
        // use the default development tenant.
        if (_environment.IsDevelopment())
        {
            if (!context.Request.Headers.TryGetValue(
                    TenantHeader,
                    out var developmentTenantHeader))
            {
                tenantId = DevelopmentTenant.DevelopmentTenantId;
            }
            else
            {
                if (!Guid.TryParse(
                        developmentTenantHeader,
                        out tenantId))
                {
                    context.Response.StatusCode =
                        StatusCodes.Status400BadRequest;

                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "X-Tenant-Id must be a valid GUID."
                    });

                    return;
                }
            }
        }
        else
        {
            // Production:
            // X-Tenant-Id is mandatory.
            if (!context.Request.Headers.TryGetValue(
                    TenantHeader,
                    out var productionTenantHeader))
            {
                context.Response.StatusCode =
                    StatusCodes.Status400BadRequest;

                await context.Response.WriteAsJsonAsync(new
                {
                    error = "X-Tenant-Id header is required."
                });

                return;
            }

            if (!Guid.TryParse(
                    productionTenantHeader,
                    out tenantId))
            {
                context.Response.StatusCode =
                    StatusCodes.Status400BadRequest;

                await context.Response.WriteAsJsonAsync(new
                {
                    error = "X-Tenant-Id must be a valid GUID."
                });

                return;
            }
        }

        // Store tenant for the current request
        tenantContext.SetTenant(tenantId);

        // Continue request pipeline
        await _next(context);
    }
}