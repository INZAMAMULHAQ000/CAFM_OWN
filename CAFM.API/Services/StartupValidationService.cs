using System;
using System.Threading.Tasks;
using CAFM.Application.Interfaces;
using CAFM.Application.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CAFM.API.Services
{
    public class StartupValidationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantContextService _tenantContextService;
        private readonly ICacheService _cacheService;
        private readonly IFeatureFlagService _featureFlagService;
        private readonly ILogger<StartupValidationService> _logger;

        public StartupValidationService(
            IUnitOfWork unitOfWork,
            ITenantContextService tenantContextService,
            ICacheService cacheService,
            IFeatureFlagService featureFlagService,
            ILogger<StartupValidationService> logger)
        {
            _unitOfWork = unitOfWork;
            _tenantContextService = tenantContextService;
            _cacheService = cacheService;
            _featureFlagService = featureFlagService;
            _logger = logger;
        }

        public async Task<bool> ValidateAsync()
        {
            _logger.LogInformation("Starting application validation...");

            try
            {
                // Validate database connectivity
                if (!await ValidateDatabaseAsync())
                {
                    _logger.LogError("Database validation failed");
                    return false;
                }

                // Validate cache connectivity
                if (!await ValidateCacheAsync())
                {
                    _logger.LogError("Cache validation failed");
                    return false;
                }

                // Validate basic tenant context functionality
                if (!await ValidateTenantContextAsync())
                {
                    _logger.LogError("Tenant context validation failed");
                    return false;
                }

                // Validate feature flags functionality
                if (!await ValidateFeatureFlagsAsync())
                {
                    _logger.LogError("Feature flags validation failed");
                    return false;
                }

                _logger.LogInformation("Application validation completed successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Application validation failed with exception");
                return false;
            }
        }

        private async Task<bool> ValidateDatabaseAsync()
        {
            try
            {
                // Test database by trying to access a simple entity
                var count = await _unitOfWork.Assets
                    .GetQueryable()
                    .Take(1)
                    .CountAsync();

                _logger.LogInformation("Database validation passed");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database validation failed");
                return false;
            }
        }

        private async Task<bool> ValidateCacheAsync()
        {
            try
            {
                var testKey = "startup-validation-test";
                var testValue = "validation";

                await _cacheService.SetAsync(testKey, testValue, TimeSpan.FromMinutes(5));
                var retrievedValue = await _cacheService.GetAsync<string>(testKey);

                if (retrievedValue != testValue)
                {
                    _logger.LogError("Cache validation failed - retrieved value doesn't match");
                    return false;
                }

                await _cacheService.RemoveAsync(testKey);

                _logger.LogInformation("Cache validation passed");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cache validation failed");
                return false;
            }
        }

        private async Task<bool> ValidateTenantContextAsync()
        {
            try
            {
                // Test tenant context service
                var tenantId = _tenantContextService.TenantId;

                _logger.LogInformation("Tenant context validation passed");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Tenant context validation failed");
                return false;
            }
        }

        private async Task<bool> ValidateFeatureFlagsAsync()
        {
            try
            {
                // Test feature flag service with a simple check
                await _featureFlagService.IsEnabledAsync("startup-test", 0);

                _logger.LogInformation("Feature flags validation passed");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Feature flags validation failed");
                return false;
            }
        }
    }
}