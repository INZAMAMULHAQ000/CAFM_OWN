using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IPpmPlanRepository : IRepository<PpmPlan>
    {
        Task<IEnumerable<PpmPlan>> GetActivePlansAsync();
        Task<PpmPlan?> GetPpmPlanWithDetailsAsync(Guid id);
    }
}
