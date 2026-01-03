using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CAFM.Application.Interfaces;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Application.Services
{
    public class FeatureFlagService : IFeatureFlagService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantContextService _tenantContextService;

        public FeatureFlagService(IUnitOfWork unitOfWork, ITenantContextService tenantContextService)
        {
            _unitOfWork = unitOfWork;
            _tenantContextService = tenantContextService;
        }

        public async Task<bool> IsEnabledAsync(string featureCode, int? tenantId = null)
        {
            var resolvedTenantId = tenantId ?? _tenantContextService.TenantId ?? 0;
            
            var featureFlag = await _unitOfWork.FeatureFlags
                .GetQueryable()
                .Where(ff => ff.FeatureCode == featureCode && ff.TenantId == resolvedTenantId)
                .FirstOrDefaultAsync();

            // If tenant-specific flag doesn't exist, check for global flag (tenantId = 0)
            if (featureFlag == null)
            {
                featureFlag = await _unitOfWork.FeatureFlags
                    .GetQueryable()
                    .Where(ff => ff.FeatureCode == featureCode && ff.TenantId == 0)
                    .FirstOrDefaultAsync();
            }

            // If no flag exists, default to false
            if (featureFlag == null)
            {
                return false;
            }

            // Check if the flag is enabled and within the valid time range
            if (!featureFlag.IsEnabled)
            {
                return false;
            }

            if (featureFlag.EnabledFrom.HasValue && DateTime.UtcNow < featureFlag.EnabledFrom)
            {
                return false;
            }

            if (featureFlag.EnabledUntil.HasValue && DateTime.UtcNow > featureFlag.EnabledUntil)
            {
                return false;
            }

            // Evaluate conditions if they exist
            if (!string.IsNullOrEmpty(featureFlag.Conditions))
            {
                return await EvaluateConditionsAsync(featureFlag);
            }

            return true;
        }

        public async Task<FeatureFlag?> GetFeatureFlagAsync(string featureCode, int? tenantId = null)
        {
            var resolvedTenantId = tenantId ?? _tenantContextService.TenantId ?? 0;
            
            var featureFlag = await _unitOfWork.FeatureFlags
                .GetQueryable()
                .Where(ff => ff.FeatureCode == featureCode && ff.TenantId == resolvedTenantId)
                .FirstOrDefaultAsync();

            // If tenant-specific flag doesn't exist, try global flag (tenantId = 0)
            if (featureFlag == null)
            {
                featureFlag = await _unitOfWork.FeatureFlags
                    .GetQueryable()
                    .Where(ff => ff.FeatureCode == featureCode && ff.TenantId == 0)
                    .FirstOrDefaultAsync();
            }

            return featureFlag;
        }

        public async Task<bool> CreateOrUpdateFeatureFlagAsync(FeatureFlag featureFlag)
        {
            try
            {
                var existingFlag = await _unitOfWork.FeatureFlags
                    .GetQueryable()
                    .Where(ff => ff.FeatureCode == featureFlag.FeatureCode && ff.TenantId == featureFlag.TenantId)
                    .FirstOrDefaultAsync();

                if (existingFlag != null)
                {
                    // Update existing flag
                    existingFlag.FeatureName = featureFlag.FeatureName;
                    existingFlag.Description = featureFlag.Description;
                    existingFlag.IsEnabled = featureFlag.IsEnabled;
                    existingFlag.Conditions = featureFlag.Conditions;
                    existingFlag.EnabledFrom = featureFlag.EnabledFrom;
                    existingFlag.EnabledUntil = featureFlag.EnabledUntil;
                    existingFlag.RolloutPercentage = featureFlag.RolloutPercentage;
                    existingFlag.UpdatedAt = DateTime.UtcNow;

                    await _unitOfWork.FeatureFlags.UpdateAsync(existingFlag);
                }
                else
                {
                    // Create new flag
                    await _unitOfWork.FeatureFlags.AddAsync(featureFlag);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SetFeatureFlagEnabledAsync(string featureCode, bool isEnabled, int? tenantId = null)
        {
            var resolvedTenantId = tenantId ?? _tenantContextService.TenantId ?? 0;
            
            var featureFlag = await _unitOfWork.FeatureFlags
                .GetQueryable()
                .Where(ff => ff.FeatureCode == featureCode && ff.TenantId == resolvedTenantId)
                .FirstOrDefaultAsync();

            if (featureFlag == null)
            {
                // Create a new feature flag if it doesn't exist
                featureFlag = new FeatureFlag
                {
                    FeatureCode = featureCode,
                    FeatureName = featureCode,
                    IsEnabled = isEnabled,
                    TenantId = resolvedTenantId
                };
                
                await _unitOfWork.FeatureFlags.AddAsync(featureFlag);
            }
            else
            {
                featureFlag.IsEnabled = isEnabled;
                await _unitOfWork.FeatureFlags.UpdateAsync(featureFlag);
            }

            return true;
        }

        public async Task<bool> EvaluateConditionsAsync(FeatureFlag featureFlag, object? context = null)
        {
            if (string.IsNullOrEmpty(featureFlag.Conditions))
            {
                return true;
            }

            try
            {
                // Parse the conditions JSON
                using var document = JsonDocument.Parse(featureFlag.Conditions);
                var root = document.RootElement;

                // Simple condition evaluation - in a real implementation, you might want to parse and evaluate complex conditions
                // For now, we'll just return true if conditions exist and are valid JSON
                return true;
            }
            catch
            {
                // If conditions can't be parsed, default to false
                return false;
            }
        }
    }
}