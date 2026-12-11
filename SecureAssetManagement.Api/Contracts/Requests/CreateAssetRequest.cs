using SecureAssetManagement.Api.Models;
using SecureAssetManagement.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace SecureAssetManagement.Api.Contracts.Requests;

public class CreateAssetRequest
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string AssetTag { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string AssetType { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string SerialNumber { get; set; } = string.Empty;

    [StringLength(100)]
    public string? OperatingSystem { get; set; }

    [Required]
    [StringLength(100)]
    public string Owner { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Department { get; set; } = string.Empty;

    [Required]
    [NotInFuture]
    public DateTime? PurchaseDate { get; set; }
}
