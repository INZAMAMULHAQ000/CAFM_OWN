using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace CAFM.Infrastructure.Repositories
{
    public class WorkOrderRepository : Repository<WorkOrder>, IWorkOrderRepository
    {
        public WorkOrderRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<WorkOrder?> GetWorkOrderWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(w => w.Tasks)
                .Include(w => w.Comments)
                .Include(w => w.Attachments)
                .Include(w => w.Priority)
                .Include(w => w.Status)
                .Include(w => w.Asset)
                .Include(w => w.Location)
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<string?> GetLastWorkOrderNumberAsync()
        {
            return await _dbSet
                .OrderByDescending(w => w.WorkOrderNumber)
                .Select(w => w.WorkOrderNumber)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<WorkOrder>> GetOverdueWorkOrdersAsync()
        {
            var now = DateTime.UtcNow;
            return await _dbSet
                .Include(w => w.Status)
                .Include(w => w.Priority)
                .Where(w => w.SLAEndTime.HasValue && 
                            w.SLAEndTime.Value < now && 
                            w.Status != null && 
                            !w.Status.IsClosedState)
                .ToListAsync();
        }
    
        public async Task<IEnumerable<WorkOrder>> GetByAssetIdAsync(Guid assetId)
        {
            return await _dbSet
                .Where(w => w.AssetId == assetId)
                .ToListAsync();
        }
    }
}
