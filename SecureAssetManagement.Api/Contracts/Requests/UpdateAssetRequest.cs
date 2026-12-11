namespace SecureAssetManagement.Api.Contracts.Requests;

public class UpdateAssetRequest : CreateAssetRequest
{
    public bool IsActive { get; set; }
}