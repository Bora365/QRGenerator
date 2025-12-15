using QRGenerator.Api.Models;

namespace QRGenerator.Api.Services;

public class AssetRepository : IAssetRepository
{
    private readonly List<BaseAsset> _assets = new();
    private int _nextId = 1;

    public AssetRepository()
    {
        SeedData();
    }

    public Task<List<BaseAsset>> GetAllAsync()
    {
        return Task.FromResult(_assets.ToList());
    }

    public Task<BaseAsset?> GetByIdAsync(int id)
    {
        return Task.FromResult(_assets.FirstOrDefault(a => a.Id == id));
    }

    public Task<BaseAsset> CreateAsync(BaseAsset asset)
    {
        asset.Id = _nextId++;
        asset.AssignedDate = DateTime.Now;
        _assets.Add(asset);
        return Task.FromResult(asset);
    }

    public Task<BaseAsset> UpdateAsync(BaseAsset asset)
    {
        var existing = _assets.FirstOrDefault(a => a.Id == asset.Id);
        if (existing == null)
            throw new ArgumentException("Asset not found");

        var index = _assets.IndexOf(existing);
        _assets[index] = asset;
        return Task.FromResult(asset);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var asset = _assets.FirstOrDefault(a => a.Id == id);
        if (asset == null)
            return Task.FromResult(false);

        _assets.Remove(asset);
        return Task.FromResult(true);
    }

    private void SeedData()
    {
        // IT Asset
        _assets.Add(new ITAsset
        {
            Id = _nextId++,
            Name = "Dell Latitude 7420",
            Description = "Kurumsal Laptop",
            AssignedPerson = "Ahmet Yılmaz",
            AssignedDate = DateTime.Now.AddMonths(-6),
            Status = AssetStatus.Active,
            MacAddress = "00:1B:44:11:3A:B7",
            SerialNumber = "DL7420-2024-001",
            RamCapacity = "16 GB",
            HasBag = true
        });

        // Vehicle Asset
        _assets.Add(new VehicleAsset
        {
            Id = _nextId++,
            Name = "Toyota Corolla",
            Description = "Kurumsal Araç",
            AssignedPerson = "Mehmet Demir",
            AssignedDate = DateTime.Now.AddMonths(-12),
            Status = AssetStatus.Active,
            PlateNumber = "34 ABC 123",
            CurrentKm = 45000,
            FuelStatus = "Full",
            InsuranceDate = DateTime.Now.AddMonths(3)
        });

        // Mobile Asset
        _assets.Add(new MobileAsset
        {
            Id = _nextId++,
            Name = "iPhone 14 Pro",
            Description = "Kurumsal Cep Telefonu",
            AssignedPerson = "Ayşe Kaya",
            AssignedDate = DateTime.Now.AddMonths(-3),
            Status = AssetStatus.Active,
            PhoneNumber = "+90 555 123 4567",
            ImeiNumber = "123456789012345",
            DataLimit = "50 GB"
        });

        // Facility Asset
        _assets.Add(new FacilityAsset
        {
            Id = _nextId++,
            Name = "Ana Ofis Binası",
            Description = "Merkez Tesis",
            AssignedPerson = "Fatma Şahin",
            AssignedDate = DateTime.Now.AddYears(-2),
            Status = AssetStatus.Active,
            Size = "5000 m²",
            ExpirationDate = DateTime.Now.AddYears(5),
            MaintenancePeriod = 6
        });
    }
}

