using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IFeatureFlagRepository : IRepository<FeatureFlag>
    {
        // Additional methods specific to FeatureFlag can be added here if needed
    }
}