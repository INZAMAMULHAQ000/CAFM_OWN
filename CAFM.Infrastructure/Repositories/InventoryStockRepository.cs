using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class InventoryStockRepository : Repository<InventoryStock>, IInventoryStockRepository
    {
        public InventoryStockRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<InventoryStock?> GetBySparePartAndLocationAsync(Guid sparePartId, Guid locationId)
        {
            return await _dbSet.FirstOrDefaultAsync(invStock => invStock.SparePartId == sparePartId && invStock.LocationId == locationId && !invStock.IsDeleted);
        }

        public async Task<IEnumerable<InventoryStock>> GetStockByLocationAsync(Guid locationId)
        {
            return await _dbSet.Where(invStock => invStock.LocationId == locationId && !invStock.IsDeleted).ToListAsync();
        }

        public async Task<IEnumerable<InventoryStock>> GetLowStockItemsAsync()
        {
            return await _dbSet
                .Include(invStock => invStock.SparePart)
                .ThenInclude(sp => sp.SpareCategory)
                .Where(invStock => invStock.QuantityOnHand <= invStock.SparePart.ReorderLevel && !invStock.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<InventoryStock>> GetStockBySparePartAsync(Guid sparePartId)
        {
            return await _dbSet.Where(invStock => invStock.SparePartId == sparePartId && !invStock.IsDeleted).ToListAsync();
        }
    }
}