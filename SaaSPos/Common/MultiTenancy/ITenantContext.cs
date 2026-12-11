namespace SaaSPos.Common.MultiTenancy;

public interface ITenantContext
{
    Guid TenantId { get; }

    bool HasTenant { get; }
    
    void SetTenant(Guid tenantId);
}