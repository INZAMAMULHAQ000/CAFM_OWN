using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;

namespace CAFM.Infrastructure.Repositories
{
    public class TenantPlanRepository : Repository<TenantPlan>, ITenantPlanRepository
    {
        public TenantPlanRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}