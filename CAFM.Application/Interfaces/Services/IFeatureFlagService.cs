using System.Threading.Tasks;
using CAFM.Domain.Entities;

namespace CAFM.Application.Interfaces.Services
{
    public interface IFeatureFlagService
    {
        Task<bool> IsEnabledAsync(string featureCode, int? tenantId = null);
        Task<FeatureFlag?> GetFeatureFlagAsync(string featureCode, int? tenantId = null);
        Task<bool> CreateOrUpdateFeatureFlagAsync(FeatureFlag featureFlag);
        Task<bool> SetFeatureFlagEnabledAsync(string featureCode, bool isEnabled, int? tenantId = null);
        Task<bool> EvaluateConditionsAsync(FeatureFlag featureFlag, object? context = null);
    }
}