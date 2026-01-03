using System;
using System.Threading;
using System.Threading.Tasks;
using CAFM.Application.Interfaces.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CAFM.API.HealthChecks
{
    public class CacheHealthCheck : IHealthCheck
    {
        private readonly ICacheService _cacheService;

        public CacheHealthCheck(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                // Test cache by setting and getting a test value
                var testKey = $"healthcheck:{Guid.NewGuid()}";
                var testValue = "test";
                
                await _cacheService.SetAsync(testKey, testValue, TimeSpan.FromSeconds(30));
                var retrievedValue = await _cacheService.GetAsync<string>(testKey);
                
                if (retrievedValue != testValue)
                {
                    return HealthCheckResult.Unhealthy("Cache test failed - unable to retrieve stored value");
                }

                // Clean up test key
                await _cacheService.RemoveAsync(testKey);
                
                return HealthCheckResult.Healthy("Cache is healthy");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy($"Cache health check failed: {ex.Message}");
            }
        }
    }
}