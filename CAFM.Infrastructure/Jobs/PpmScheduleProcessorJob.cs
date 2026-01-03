using System;
using System.Linq;
using System.Threading.Tasks;
using CAFM.Application.Interfaces;
using CAFM.Application.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CAFM.Infrastructure.Jobs
{
    public class PpmScheduleProcessorJob
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly ITenantContextService _tenantContextService;
        private readonly ILogger<PpmScheduleProcessorJob> _logger;

        public PpmScheduleProcessorJob(
            IUnitOfWork unitOfWork,
            ILoggingService loggingService,
            ITenantContextService tenantContextService,
            ILogger<PpmScheduleProcessorJob> logger)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _tenantContextService = tenantContextService;
            _logger = logger;
        }

        public async Task ProcessPpmSchedulesAsync()
        {
            try
            {
                _logger.LogInformation("Starting PPM schedule processing job");

                // Get all PPM schedules that are due for today or overdue
                var today = DateTime.Today;
                var ppmSchedules = await _unitOfWork.PpmSchedules
                    .GetQueryable()
                    .Where(ps => ps.NextDueDate <= today && ps.IsActive)
                    .ToListAsync();

                foreach (var schedule in ppmSchedules)
                {
                    try
                    {
                        // Create a work order for this PPM schedule
                        var workOrder = new Domain.Entities.WorkOrder
                        {
                            TenantId = schedule.TenantId,
                            Title = $"PPM - {schedule.PpmPlan?.Name ?? "Maintenance"}",
                            Description = $"Preventive maintenance for asset: {schedule.PpmPlan?.Asset?.Name ?? "Unknown Asset"}",
                            PriorityId = schedule.PpmPlan?.PriorityId ?? Guid.Empty,
                            StatusId = GetDefaultStatusId(), // You would implement this to get the default "Scheduled" status
                            LocationId = schedule.PpmPlan?.Asset?.LocationId,
                            AssetId = schedule.PpmPlan?.AssetId,
                            CreatedBy = "System"
                        };

                        await _unitOfWork.WorkOrders.AddAsync(workOrder);

                        // Update the schedule's next due date based on its frequency
                        schedule.NextDueDate = CalculateNextDueDate(schedule, today);
                        schedule.LastExecutedAt = DateTime.UtcNow;
                        schedule.WorkOrderId = workOrder.Id; // Link the work order to the schedule

                        await _unitOfWork.PpmSchedules.UpdateAsync(schedule);

                        _loggingService.LogInformation($"Created PPM work order for schedule {schedule.Id}",
                            new System.Collections.Generic.Dictionary<string, object>
                            {
                                ["ScheduleId"] = schedule.Id,
                                ["WorkOrderId"] = workOrder.Id,
                                ["TenantId"] = schedule.TenantId,
                                ["AssetId"] = schedule.PpmPlan?.AssetId
                            });
                    }
                    catch (Exception ex)
                    {
                        _loggingService.LogError(ex, $"Failed to process PPM schedule {schedule.Id}",
                            new System.Collections.Generic.Dictionary<string, object>
                            {
                                ["ScheduleId"] = schedule.Id,
                                ["TenantId"] = schedule.TenantId
                            });
                    }
                }

                _logger.LogInformation($"PPM schedule processing job completed. Processed {ppmSchedules.Count} schedules");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during PPM schedule processing");
                _loggingService.LogError(ex, "PPM schedule processor job failed");
            }
        }

        private Guid GetDefaultStatusId()
        {
            // This should return the ID of the default "Scheduled" status
            // In a real implementation, you might fetch this from configuration or the database
            return Guid.NewGuid(); // Placeholder - implement based on your status system
        }

        private DateTime CalculateNextDueDate(Domain.Entities.PpmSchedule schedule, DateTime lastDate)
        {
            // This is a simplified calculation - in a real implementation, 
            // you would have more complex logic based on the schedule frequency
            return lastDate.AddDays(30); // Default to monthly
        }
    }
}