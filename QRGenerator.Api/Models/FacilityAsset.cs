namespace QRGenerator.Api.Models;

public class FacilityAsset : BaseAsset
{
    public string Size { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; }
    public int MaintenancePeriod { get; set; }
    
    public override string AssetType => "Facility";
}

