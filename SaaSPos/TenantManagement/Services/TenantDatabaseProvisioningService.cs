using TenantManagement.Infrastructure.Persistence;
namespace TenantManagement.Services;

public class TenantDatabaseProvisioningService
{
    private readonly SqlServerDatabaseCreator _databaseCreator;
    private readonly ProductMigrationRunner _productMigration;
    private readonly OrderMigrationRunner _orderMigration;

    public TenantDatabaseProvisioningService(
        SqlServerDatabaseCreator databaseCreator,
        ProductMigrationRunner productMigration,
        OrderMigrationRunner orderMigration)    
    {
        _databaseCreator = databaseCreator;
        _productMigration = productMigration;
        _orderMigration = orderMigration;
    }

    public async Task ProvisionAsync(
        string productDbName,
        string orderDbName,
        string productConnectionString,
        string orderConnectionString)
    {
        // STEP 1: Create Product database
        await _databaseCreator.CreateDatabaseAsync(productDbName);

        // STEP 2: Apply Product migrations
        await _productMigration.MigrateAsync(
            productConnectionString);

        // STEP 3: Create Order database
        await _databaseCreator.CreateDatabaseAsync(orderDbName);

        // STEP 4: Apply Order migrations
        await _orderMigration.MigrateAsync(
            orderConnectionString);
    }
}