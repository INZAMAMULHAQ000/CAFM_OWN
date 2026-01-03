using System;
using System.Threading;
using System.Threading.Tasks;
using CAFM.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CAFM.API.HealthChecks
{
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly IUnitOfWork _unitOfWork;

        public DatabaseHealthCheck(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                // Test database connectivity by attempting a simple query
                var testQuery = _unitOfWork.Assets.GetQueryable();
                await testQuery.Take(1).ToListAsync(cancellationToken);
                
                return HealthCheckResult.Healthy("Database connection is healthy");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy($"Database connection failed: {ex.Message}");
            }
        }
    }
}