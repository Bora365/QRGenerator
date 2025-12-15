using QRGenerator.Api.Models;

namespace QRGenerator.Api.Services;

public interface IItemRepository
{
    Item? GetByCode(string itemCode);
    IEnumerable<Item> GetAll();
}

