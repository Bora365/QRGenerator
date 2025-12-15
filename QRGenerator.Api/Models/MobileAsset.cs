namespace QRGenerator.Api.Models;

public class MobileAsset : BaseAsset
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string ImeiNumber { get; set; } = string.Empty;
    public string DataLimit { get; set; } = string.Empty;
    
    public override string AssetType => "Mobile";
}

