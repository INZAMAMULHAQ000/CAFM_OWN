using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Domain.Interfaces
{
    public interface IInventoryTransactionRepository : IRepository<InventoryTransaction>
    {
        Task<IEnumerable<InventoryTransaction>> GetTransactionsBySparePartAsync(Guid sparePartId);
        Task<IEnumerable<InventoryTransaction>> GetTransactionsByWorkOrderAsync(Guid workOrderId);
        Task<IEnumerable<InventoryTransaction>> GetTransactionsByLocationAsync(Guid locationId);
        Task<IEnumerable<InventoryTransaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}