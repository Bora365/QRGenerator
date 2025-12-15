using QRGenerator.Api.Models;

namespace QRGenerator.Api.Services;

public interface IAssetRepository
{
    Task<List<BaseAsset>> GetAllAsync();
    Task<BaseAsset?> GetByIdAsync(int id);
    Task<BaseAsset> CreateAsync(BaseAsset asset);
    Task<BaseAsset> UpdateAsync(BaseAsset asset);
    Task<bool> DeleteAsync(int id);
}

