namespace QRGenerator.Api.Models;

public class ITAsset : BaseAsset
{
    public string MacAddress { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string RamCapacity { get; set; } = string.Empty;
    public bool HasBag { get; set; }
    
    public override string AssetType => "IT";
}

