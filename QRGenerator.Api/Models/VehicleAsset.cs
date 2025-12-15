namespace QRGenerator.Api.Models;

public class VehicleAsset : BaseAsset
{
    public string PlateNumber { get; set; } = string.Empty;
    public int CurrentKm { get; set; }
    public string FuelStatus { get; set; } = string.Empty;
    public DateTime InsuranceDate { get; set; }
    
    public override string AssetType => "Vehicle";
}

