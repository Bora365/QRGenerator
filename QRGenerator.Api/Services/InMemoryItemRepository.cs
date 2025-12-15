using QRGenerator.Api.Models;

namespace QRGenerator.Api.Services;

public class InMemoryItemRepository : IItemRepository
{
    private readonly List<Item> _items = new()
    {
        // Toyota Corolla
        new Item
        {
            ItemCode = "CAR-TY-COROLLA-001",
            ItemType = "Car",
            Name = "Toyota Corolla 1.6",
            Description = "Havuz araç - operasyon kullanımı",
            SerialNumber = "JTDBR32E4M1234567",
            InventoryNumber = "ARAC-2021-0001",
            Location = "Otopark A, Sıra 3, Park 12",
            Attributes =
            {
                ["Plate"] = "34 ABC 123",
                ["ModelYear"] = "2021",
                ["Color"] = "Beyaz",
                ["Fuel"] = "Benzin",
                ["Usage"] = "Havuz Araç"
            }
        },
        // Dell Latitude
        new Item
        {
            ItemCode = "PC-DELL-LAT-5420-015",
            ItemType = "Laptop",
            Name = "Dell Latitude 5420",
            Description = "Ofis kullanımı için kurumsal dizüstü",
            SerialNumber = "DL-5420-2022-0015",
            InventoryNumber = "PC-2022-0015",
            Location = "Merkez Ofis, 3. Kat, IT Dolabı",
            Attributes =
            {
                ["CPU"] = "Intel Core i7-1165G7",
                ["RAM"] = "16 GB DDR4",
                ["Disk"] = "512 GB NVMe SSD",
                ["OS"] = "Windows 11 Pro",
                ["AssignedUser"] = "Bora Yılmaz"
            }
        },
        // Fiat Egea
        new Item
        {
            ItemCode = "CAR-FI-EGEA-008",
            ItemType = "Car",
            Name = "Fiat Egea 1.3 Multijet",
            Description = "Saha satış aracı",
            SerialNumber = "EGEA-1.3-2020-0008",
            InventoryNumber = "ARAC-2020-0008",
            Location = "Otopark B, Sıra 2, Park 5",
            Attributes =
            {
                ["Plate"] = "34 XYZ 456",
                ["ModelYear"] = "2020",
                ["Color"] = "Gri",
                ["Fuel"] = "Dizel",
                ["Usage"] = "Saha Satış"
            }
        },
        // HP ProBook
        new Item
        {
            ItemCode = "PC-HP-PROBOOK-450G8-009",
            ItemType = "Laptop",
            Name = "HP ProBook 450 G8",
            Description = "Satış ekibi için taşınabilir dizüstü",
            SerialNumber = "HP-450G8-2021-0009",
            InventoryNumber = "PC-2021-0009",
            Location = "Merkez Ofis, 2. Kat, Satış Dolabı",
            Attributes =
            {
                ["CPU"] = "Intel i5-1135G7",
                ["RAM"] = "8 GB DDR4",
                ["Disk"] = "256 GB NVMe SSD",
                ["OS"] = "Windows 10 Pro",
                ["AssignedUser"] = "Satış Ekibi"
            }
        }
    };

    public Item? GetByCode(string itemCode) =>
        _items.FirstOrDefault(i =>
            string.Equals(i.ItemCode, itemCode, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Item> GetAll() => _items;
}

