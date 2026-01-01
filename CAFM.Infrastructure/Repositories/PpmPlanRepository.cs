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
    public class PpmPlanRepository : Repository<PpmPlan>, IPpmPlanRepository
    {
        public PpmPlanRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PpmPlan>> GetActivePlansAsync()
        {
            return await _dbSet
                .Where(p => p.IsActive && !p.IsDeleted)
                .Include(p => p.ChecklistItems)
                .ToListAsync();
        }

        public async Task<PpmPlan?> GetPpmPlanWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(p => p.Asset)
                .Include(p => p.Priority)
                .Include(p => p.ChecklistItems)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        }
    }
}
