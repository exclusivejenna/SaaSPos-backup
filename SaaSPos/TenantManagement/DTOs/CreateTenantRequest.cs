using System.ComponentModel.DataAnnotations;

namespace TenantManagement.DTOs;

public class CreateTenantRequest
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Shared|Dedicated)$",
    ErrorMessage = "DatabaseStrategy must be Shared or Dedicated.")]
    public string DatabaseStrategy { get; set; } = "Shared";


    public string? ConnectionStringSecretName { get; set; }
}
