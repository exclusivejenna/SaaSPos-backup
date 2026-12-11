
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TenantManagement.DTOs;
using TenantManagement.Domain.Entities;
using TenantManagement.Infrastructure.Persistence;

namespace TenantManagement.Services;

public class TenantService : ITenantService
{
    private readonly TenantDbContext _context;
    private readonly TenantDatabaseProvisioningService _provisioningService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TenantService> _logger;

    public TenantService(
        TenantDbContext context,
        TenantDatabaseProvisioningService provisioningService,
        IConfiguration configuration,
        ILogger<TenantService> logger)
    {
        _context = context;
        _provisioningService = provisioningService;
        _configuration = configuration;
        _logger = logger;
    }

    // CREATE TENANT
    public async Task<TenantResponse> CreateTenantAsync(
        CreateTenantRequest request)
    {
        var strategy = request.DatabaseStrategy?.Trim();

        if (string.IsNullOrWhiteSpace(strategy))
            throw new ArgumentException("Database strategy is required.");

        if (!strategy.Equals("Shared", StringComparison.OrdinalIgnoreCase) &&
            !strategy.Equals("Dedicated", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Database strategy must be Shared or Dedicated.");
        }

        var isDedicated = strategy.Equals(
            "Dedicated", StringComparison.OrdinalIgnoreCase);

        var tenantId = Guid.NewGuid();

        var tenant = new Tenant
        {
            Id = tenantId,
            Name = request.Name.Trim(),
            DatabaseStrategy = isDedicated ? "Dedicated" : "Shared",
            ConnectionStringSecretName = null,
            IsActive = !isDedicated,
            CreatedAtUtc = DateTime.UtcNow,

            ProvisioningStatus = isDedicated
                ? "Pending"
                : "Provisioned",

            ProductDatabaseName = isDedicated
                ? $"SaaSPos_Product_{tenantId:N}"
                : null,

            OrderDatabaseName = isDedicated
                ? $"SaaSPos_Order_{tenantId:N}"
                : null
        };

        // STEP 1: Save tenant record first.
        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync();

        // STEP 2: Shared tenant does not need new databases.
        if (!isDedicated)
        {
            return MapToResponse(tenant);
        }

        // STEP 3: Dedicated tenant gets separate databases.
        try
        {
            var productConnectionString =
                BuildConnectionString(tenant.ProductDatabaseName!);

            var orderConnectionString =
                BuildConnectionString(tenant.OrderDatabaseName!);

            await _provisioningService.ProvisionAsync(
                tenant.ProductDatabaseName!,
                tenant.OrderDatabaseName!,
                productConnectionString,
                orderConnectionString);

            // Activate only after both databases are migrated.
            tenant.ProvisioningStatus = "Provisioned";
            tenant.IsActive = true;
            tenant.ProvisioningError = null;
        }
        catch (Exception ex)
        {
            tenant.ProvisioningStatus = "Failed";
            tenant.IsActive = false;

            // Keep detailed errors in server logs.
            _logger.LogError(
                ex,
                "Database provisioning failed for tenant {TenantId}",
                tenant.Id);

            tenant.ProvisioningError =
                "Database provisioning failed. Please retry.";
        }

        await _context.SaveChangesAsync();

        return MapToResponse(tenant);
    }

    // GET TENANT BY ID
    public async Task<TenantResponse?> GetTenantByIdAsync(
        Guid tenantId)
    {
        var tenant = await _context.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == tenantId);

        return tenant == null ? null : MapToResponse(tenant);
    }

    // ACTIVATE / DEACTIVATE TENANT
    public async Task<bool> UpdateTenantStatusAsync(
        Guid tenantId,
        bool isActive)
    {
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(x => x.Id == tenantId);

        if (tenant == null)
            return false;

        // Do not activate a tenant whose databases failed provisioning.
        if (isActive &&
            tenant.DatabaseStrategy == "Dedicated" &&
            tenant.ProvisioningStatus != "Provisioned")
        {
            throw new InvalidOperationException(
                "Cannot activate tenant until database provisioning succeeds.");
        }

        tenant.IsActive = isActive;

        await _context.SaveChangesAsync();

        return true;
    }

    // BUILD CONNECTION STRING FOR A TENANT DATABASE
    private string BuildConnectionString(string databaseName)
    {
        var baseConnectionString =
            _configuration.GetConnectionString("DefaultConn");

        if (string.IsNullOrWhiteSpace(baseConnectionString))
        {
            throw new InvalidOperationException(
                "DefaultConn connection string is missing.");
        }

        var builder =
            new SqlConnectionStringBuilder(baseConnectionString)
            {
                InitialCatalog = databaseName
            };

        return builder.ConnectionString;
    }

    // ENTITY TO DTO MAPPING
    private static TenantResponse MapToResponse(Tenant tenant)
    {
        return new TenantResponse
        {
            Id = tenant.Id,
            Name = tenant.Name,
            DatabaseStrategy = tenant.DatabaseStrategy,
            IsActive = tenant.IsActive,
            CreatedAtUtc = tenant.CreatedAtUtc
        };
    }
}
