
using TenantManagement.DTOs;

namespace TenantManagement.Services;

public interface ITenantService
{
    Task<TenantResponse> CreateTenantAsync(
        CreateTenantRequest request);

    Task<TenantResponse?> GetTenantByIdAsync(
        Guid tenantId);

    Task<bool> UpdateTenantStatusAsync(
        Guid tenantId,
        bool isActive);
}
