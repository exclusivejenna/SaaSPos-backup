

namespace SaaSPos.Common.MultiTenancy.Database
{
    public interface ITenantDatabaseResolver
    {
        Task<string> GetProductDatabaseConnectionStringAsync(
            Guid tenantId,
            CancellationToken cancellationToken = default);

        Task<string> GetOrderDatabaseConnectionStringAsync(
            Guid tenantId,
            CancellationToken cancellationToken = default);
    }
}
