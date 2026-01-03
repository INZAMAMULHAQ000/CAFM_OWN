using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CAFM.Application.Interfaces;
using CAFM.Application.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CAFM.API.HealthChecks
{
    public class TenantHealthCheck : IHealthCheck
    {
        private readonly ITenantContextService _tenantContextService;
        private readonly IUnitOfWork _unitOfWork;

        public TenantHealthCheck(ITenantContextService tenantContextService, IUnitOfWork unitOfWork)
        {
            _tenantContextService = tenantContextService;
            _unitOfWork = unitOfWork;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var tenantId = _tenantContextService.TenantId;
                
                if (!tenantId.HasValue)
                {
                    return HealthCheckResult.Healthy("No tenant context - global services healthy");
                }

                // Check tenant-specific data access
                var assetCount = await _unitOfWork.Assets
                    .GetQueryable()
                    .Where(a => a.TenantId == tenantId.Value)
                    .Take(1)
                    .CountAsync(cancellationToken);

                // Check tenant plan limits
                var tenantPlan = await _unitOfWork.TenantPlans
                    .GetQueryable()
                    .Where(tp => tp.TenantId == tenantId.Value && tp.IsActive)
                    .FirstOrDefaultAsync(cancellationToken);

                if (tenantPlan != null)
                {
                    // Check if tenant is within limits
                    var issues = new System.Collections.Generic.List<string>();
                    
                    if (tenantPlan.MaxAssets != -1 && tenantPlan.CurrentAssetCount > tenantPlan.MaxAssets)
                    {
                        issues.Add($"Assets limit exceeded: {tenantPlan.CurrentAssetCount}/{tenantPlan.MaxAssets}");
                    }
                    
                    if (issues.Count > 0)
                    {
                        return HealthCheckResult.Degraded($"Tenant health issues: {string.Join(", ", issues)}");
                    }
                }

                return HealthCheckResult.Healthy($"Tenant {tenantId} is healthy");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy($"Tenant health check failed: {ex.Message}");
            }
        }
    }
}