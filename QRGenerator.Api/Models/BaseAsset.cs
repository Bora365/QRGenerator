namespace QRGenerator.Api.Models;

public abstract class BaseAsset
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AssignedPerson { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
    public AssetStatus Status { get; set; }
    
    public abstract string AssetType { get; }
}

public enum AssetStatus
{
    Active,
    Inactive,
    Maintenance,
    Retired
}

