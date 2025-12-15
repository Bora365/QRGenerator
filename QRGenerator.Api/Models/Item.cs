namespace QRGenerator.Api.Models;

public class Item
{
    public string ItemCode { get; set; } = string.Empty;   // Barkod/QR ile ilişkilendirilecek kod
    public string ItemType { get; set; } = string.Empty;   // Car, Laptop vb.
    public string Name { get; set; } = string.Empty;       // Gösterilecek isim
    public string Description { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;   // Depo/Raf/Bölge
    public Dictionary<string, string> Attributes { get; set; } = new();
}

