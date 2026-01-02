using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class WorkOrderSpareRepository : Repository<WorkOrderSpare>, IWorkOrderSpareRepository
    {
        public WorkOrderSpareRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<WorkOrderSpare>> GetByWorkOrderAsync(Guid workOrderId)
        {
            return await _dbSet.Where(wos => wos.WorkOrderId == workOrderId && !wos.IsDeleted).ToListAsync();
        }

        public async Task<IEnumerable<WorkOrderSpare>> GetBySparePartAsync(Guid sparePartId)
        {
            return await _dbSet.Where(wos => wos.SparePartId == sparePartId && !wos.IsDeleted).ToListAsync();
        }

        public async Task<WorkOrderSpare?> GetByWorkOrderAndSparePartAsync(Guid workOrderId, Guid sparePartId)
        {
            return await _dbSet.FirstOrDefaultAsync(wos => wos.WorkOrderId == workOrderId && wos.SparePartId == sparePartId && !wos.IsDeleted);
        }
    }
}