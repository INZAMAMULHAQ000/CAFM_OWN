using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class InventoryTransactionRepository : Repository<InventoryTransaction>, IInventoryTransactionRepository
    {
        public InventoryTransactionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<InventoryTransaction>> GetTransactionsBySparePartAsync(Guid sparePartId)
        {
            return await _dbSet.Where(it => it.SparePartId == sparePartId && !it.IsDeleted).ToListAsync();
        }

        public async Task<IEnumerable<InventoryTransaction>> GetTransactionsByWorkOrderAsync(Guid workOrderId)
        {
            return await _dbSet.Where(it => it.ReferenceType == ReferenceType.WorkOrder && it.ReferenceId == workOrderId && !it.IsDeleted).ToListAsync();
        }

        public async Task<IEnumerable<InventoryTransaction>> GetTransactionsByLocationAsync(Guid locationId)
        {
            return await _dbSet
                .Include(it => it.SparePart)
                .ThenInclude(sp => sp.SpareCategory)
                .Include(it => it.InventoryStock)
                .Where(it => it.InventoryStock.LocationId == locationId && !it.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<InventoryTransaction>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet.Where(it => it.TransactionDate >= startDate && it.TransactionDate <= endDate && !it.IsDeleted).ToListAsync();
        }
    }
}