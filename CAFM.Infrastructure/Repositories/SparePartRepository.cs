using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class SparePartRepository : Repository<SparePart>, ISparePartRepository
    {
        public SparePartRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<SparePart?> GetByPartCodeAsync(string partCode)
        {
            return await _dbSet.FirstOrDefaultAsync(sp => sp.PartCode == partCode && !sp.IsDeleted);
        }

        public async Task<IEnumerable<SparePart>> GetActiveSparePartsAsync()
        {
            return await _dbSet.Where(sp => sp.IsActive && !sp.IsDeleted).ToListAsync();
        }

        public async Task<IEnumerable<SparePart>> GetSparePartsByCategoryAsync(Guid categoryId)
        {
            return await _dbSet.Where(sp => sp.SpareCategoryId == categoryId && !sp.IsDeleted).ToListAsync();
        }
    }
}