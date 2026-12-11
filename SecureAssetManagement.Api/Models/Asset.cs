using SecureAssetManagement.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace SecureAssetManagement.Api.Models
{
    public class Asset
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string AssetTag { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string AssetType { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string SerialNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string OperatingSystem { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Owner { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [NotInFuture(ErrorMessage = "Purchase date cannot be in the future.")]
        public DateTime PurchaseDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
