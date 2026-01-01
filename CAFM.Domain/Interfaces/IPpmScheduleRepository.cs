using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IPpmScheduleRepository : IRepository<PpmSchedule>
    {
        Task<IEnumerable<PpmSchedule>> GetPendingSchedulesAsync(DateTime date);
        Task<IEnumerable<PpmSchedule>> GetUpcomingSchedulesAsync(DateTime fromDate, DateTime toDate);
        Task<bool> ExistsAsync(Guid ppmPlanId, DateTime scheduledDate);
        Task<IEnumerable<PpmSchedule>> GetSchedulesByPlanIdAsync(Guid ppmPlanId);
        Task<IEnumerable<PpmSchedule>> GetAllSchedulesWithWorkOrdersAsync();
    }
}
