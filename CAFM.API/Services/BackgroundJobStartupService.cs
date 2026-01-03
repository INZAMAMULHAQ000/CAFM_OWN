using CAFM.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CAFM.API.Services
{
    public class BackgroundJobStartupService : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BackgroundJobStartupService> _logger;

        public BackgroundJobStartupService(IServiceProvider serviceProvider, ILogger<BackgroundJobStartupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting background job registration...");

            using var scope = _serviceProvider.CreateScope();
            var backgroundJobService = scope.ServiceProvider.GetRequiredService<IBackgroundJobService>();

            try
            {
                // Schedule SLA breach checker to run every hour
                await backgroundJobService.ScheduleRecurringAsync(
                    "sla-breach-checker",
                    "SlaBreachChecker",
                    "0 0 * * * *", // Every hour at minute 0
                    async () =>
                    {
                        using var innerScope = _serviceProvider.CreateScope();
                        var job = innerScope.ServiceProvider.GetRequiredService<SlaBreachCheckerJob>();
                        await job.CheckSlaBreachesAsync();
                    });

                // Schedule PPM schedule processor to run daily at 2 AM
                await backgroundJobService.ScheduleRecurringAsync(
                    "ppm-schedule-processor",
                    "PpmScheduleProcessor",
                    "0 0 2 * * *", // Daily at 2 AM
                    async () =>
                    {
                        using var innerScope = _serviceProvider.CreateScope();
                        var job = innerScope.ServiceProvider.GetRequiredService<PpmScheduleProcessorJob>();
                        await job.ProcessPpmSchedulesAsync();
                    });

                // Schedule predictive alert evaluation to run every 6 hours
                await backgroundJobService.ScheduleRecurringAsync(
                    "predictive-alert-evaluator",
                    "PredictiveAlertEvaluation",
                    "0 0 */6 * * *", // Every 6 hours
                    async () =>
                    {
                        using var innerScope = _serviceProvider.CreateScope();
                        var job = innerScope.ServiceProvider.GetRequiredService<PredictiveAlertEvaluationJob>();
                        await job.EvaluatePredictiveAlertsAsync();
                    });

                _logger.LogInformation("Background jobs registered successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while registering background jobs");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Stopping background job service...");
            return Task.CompletedTask;
        }
    }
}