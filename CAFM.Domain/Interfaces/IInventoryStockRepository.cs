using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Domain.Interfaces
{
    public interface IInventoryStockRepository : IRepository<InventoryStock>
    {
        Task<InventoryStock?> GetBySparePartAndLocationAsync(Guid sparePartId, Guid locationId);
        Task<IEnumerable<InventoryStock>> GetStockByLocationAsync(Guid locationId);
        Task<IEnumerable<InventoryStock>> GetLowStockItemsAsync();
        Task<IEnumerable<InventoryStock>> GetStockBySparePartAsync(Guid sparePartId);
    }
}