namespace SecureAssetManagement.Api.Contracts.Responses;

public class AssetResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string AssetTag { get; set; } = string.Empty;

    public string AssetType { get; set; } = string.Empty;

    public string SerialNumber { get; set; } = string.Empty;

    public string? OperatingSystem { get; set; }

    public string Owner { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; }

    public bool IsActive { get; set; }
}
