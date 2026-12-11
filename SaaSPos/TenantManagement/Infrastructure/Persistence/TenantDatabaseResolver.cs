using Microsoft.EntityFrameworkCore;
using TenantManagement.Domain.Entities;
using TenantManagement.Infrastructure.Persistence;

namespace SaaSPos.Common.MultiTenancy.Database;

public sealed  class TenantDatabaseResolver : ITenantDatabaseResolver
{
    private readonly TenantDbContext _tenantDbContext;
    private readonly IConfiguration _configuration;

    public TenantDatabaseResolver(
        TenantDbContext tenantDbContext,
        IConfiguration configuration)
    {
        _tenantDbContext = tenantDbContext;
        _configuration = configuration;
    }

    public Task<string> GetProductDatabaseConnectionStringAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        return ResolveConnectionStringAsync(
            tenantId, true, cancellationToken);
    }

    public Task<string> GetOrderDatabaseConnectionStringAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        return ResolveConnectionStringAsync(
            tenantId, false, cancellationToken);
    }

    private async Task<string> ResolveConnectionStringAsync(
        Guid tenantId,
        bool isProductDatabase,
        CancellationToken cancellationToken)
    {
        var tenant = await _tenantDbContext.Tenants
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.Id == tenantId,
                cancellationToken);

        if (tenant is null || !tenant.IsActive)
        {
            throw new InvalidOperationException(
                "Tenant was not found or is inactive.");
        }

        string? connectionString;

        if (tenant.DatabaseStrategy == "Shared")
        {
            connectionString = _configuration[
                isProductDatabase
                    ? "ConnectionStrings:SharedProductDb"
                    : "ConnectionStrings:SharedOrderDb"];
        }
        //else if (tenant.DatabaseStrategy == "Dedicated")
        //{
        //    connectionString = isProductDatabase
        //        ? tenant.ProductConnectionString
        //        : tenant.OrderConnectionString;
        //}
        else
        {
            throw new InvalidOperationException(
                $"Unsupported database strategy: {tenant.DatabaseStrategy}");
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database connection string is not configured.");
        }

        return connectionString;
    }
}