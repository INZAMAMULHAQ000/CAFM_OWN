using System;
using System.Linq;
using System.Threading.Tasks;
using CAFM.Application.Interfaces;
using CAFM.Application.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CAFM.Infrastructure.Jobs
{
    public class SlaBreachCheckerJob
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly ITenantContextService _tenantContextService;
        private readonly ILogger<SlaBreachCheckerJob> _logger;

        public SlaBreachCheckerJob(
            IUnitOfWork unitOfWork, 
            ILoggingService loggingService,
            ITenantContextService tenantContextService,
            ILogger<SlaBreachCheckerJob> logger)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _tenantContextService = tenantContextService;
            _logger = logger;
        }

        public async Task CheckSlaBreachesAsync()
        {
            try
            {
                _logger.LogInformation("Starting SLA breach check job");
                
                // Get all work orders that are not completed and have exceeded their SLA
                var workOrders = await _unitOfWork.WorkOrders
                    .GetQueryable()
                    .Where(wo => !wo.Status.Name.Equals("Completed", StringComparison.OrdinalIgnoreCase) &&
                                !wo.Status.Name.Equals("Closed", StringComparison.OrdinalIgnoreCase))
                    .ToListAsync();

                foreach (var workOrder in workOrders)
                {
                    // For each work order, check if SLA has been breached
                    // This is a simplified check - in a real implementation you'd have more complex SLA logic
                    if (workOrder.CreatedAt.AddDays(7) < DateTime.UtcNow) // Assuming 7-day SLA for example
                    {
                        // Log the SLA breach
                        _loggingService.LogWarning($"SLA breach detected for Work Order {workOrder.Id}", 
                            new System.Collections.Generic.Dictionary<string, object>
                            {
                                ["WorkOrderId"] = workOrder.Id,
                                ["TenantId"] = workOrder.TenantId,
                                ["CreatedAt"] = workOrder.CreatedAt,
                                ["SlaDueDate"] = workOrder.CreatedAt.AddDays(7)
                            });
                        
                        // Here you could send notifications, update status, etc.
                        // For now, just log the breach
                    }
                }

                _logger.LogInformation("SLA breach check job completed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during SLA breach check");
                _loggingService.LogError(ex, "SLA breach checker job failed");
            }
        }
    }
}