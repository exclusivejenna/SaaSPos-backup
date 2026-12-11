
namespace TenantManagement.DTOs;




public class TenantResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string DatabaseStrategy { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public string ProvisioningStatus { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}

