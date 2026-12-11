namespace TenantManagement.Domain.Entities;
public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    // Shared or Dedicated
    public string DatabaseStrategy { get; set; } = "Shared";
    // Existing configuration reference, if needed
    public string? ConnectionStringSecretName { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    // Runtime provisioning information
    public string ProvisioningStatus { get; set; } = "Pending";
    // Dedicated database names
    public string? ProductDatabaseName { get; set; }
    public string? OrderDatabaseName { get; set; }
    // Internal provisioning error
    public string? ProvisioningError { get; set; }
}
