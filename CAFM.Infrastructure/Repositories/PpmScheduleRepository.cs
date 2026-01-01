using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class PpmScheduleRepository : Repository<PpmSchedule>, IPpmScheduleRepository
    {
        public PpmScheduleRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PpmSchedule>> GetPendingSchedulesAsync(DateTime date)
        {
            return await _dbSet
                .Include(s => s.PpmPlan)
                    .ThenInclude(p => p.Asset)
                .Include(s => s.PpmPlan)
                    .ThenInclude(p => p.Priority)
                .Where(s => s.ScheduledDate <= date && !s.IsWorkOrderCreated && !s.IsDeleted && s.PpmPlan.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<PpmSchedule>> GetUpcomingSchedulesAsync(DateTime fromDate, DateTime toDate)
        {
            return await _dbSet
                .Include(s => s.PpmPlan)
                    .ThenInclude(p => p.Asset)
                .Where(s => s.ScheduledDate >= fromDate && s.ScheduledDate <= toDate && !s.IsDeleted)
                .OrderBy(s => s.ScheduledDate)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(Guid ppmPlanId, DateTime scheduledDate)
        {
            return await _dbSet
                .AnyAsync(s => s.PpmPlanId == ppmPlanId && s.ScheduledDate.Date == scheduledDate.Date && !s.IsDeleted);
        }

        public async Task<IEnumerable<PpmSchedule>> GetSchedulesByPlanIdAsync(Guid ppmPlanId)
        {
             return await _dbSet
                .Where(s => s.PpmPlanId == ppmPlanId && !s.IsDeleted)
                .OrderBy(s => s.ScheduledDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<PpmSchedule>> GetAllSchedulesWithWorkOrdersAsync()
        {
            return await _dbSet
                .Include(s => s.WorkOrder)
                    .ThenInclude(w => w.Status)
                .Where(s => !s.IsDeleted)
                .ToListAsync();
        }
    }
}
