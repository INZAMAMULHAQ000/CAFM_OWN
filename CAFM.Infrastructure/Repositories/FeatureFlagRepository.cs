using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;

namespace CAFM.Infrastructure.Repositories
{
    public class FeatureFlagRepository : Repository<FeatureFlag>, IFeatureFlagRepository
    {
        public FeatureFlagRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}