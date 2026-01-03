using System;
using System.Linq;
using System.Threading.Tasks;
using CAFM.Application.Interfaces;
using CAFM.Application.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CAFM.Infrastructure.Jobs
{
    public class PredictiveAlertEvaluationJob
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggingService _loggingService;
        private readonly ITenantContextService _tenantContextService;
        private readonly ILogger<PredictiveAlertEvaluationJob> _logger;

        public PredictiveAlertEvaluationJob(
            IUnitOfWork unitOfWork,
            ILoggingService loggingService,
            ITenantContextService tenantContextService,
            ILogger<PredictiveAlertEvaluationJob> logger)
        {
            _unitOfWork = unitOfWork;
            _loggingService = loggingService;
            _tenantContextService = tenantContextService;
            _logger = logger;
        }

        public async Task EvaluatePredictiveAlertsAsync()
        {
            try
            {
                _logger.LogInformation("Starting predictive alert evaluation job");

                // Get all assets that have predictive signals or condition readings that might indicate issues
                var assets = await _unitOfWork.Assets
                    .GetQueryable()
                    .Where(a => a.IsCritical) // Only evaluate critical assets
                    .ToListAsync();

                foreach (var asset in assets)
                {
                    try
                    {
                        // Check for any high-risk conditions or failure patterns
                        var highRiskConditions = await _unitOfWork.AssetConditionReadings
                            .GetQueryable()
                            .Where(acr => acr.AssetId == asset.Id && 
                                         acr.Timestamp >= DateTime.UtcNow.AddHours(-24) && // Last 24 hours
                                         acr.RiskScore > 0.8) // High risk threshold
                            .ToListAsync();

                        if (highRiskConditions.Any())
                        {
                            // Create an alert for this asset
                            var alert = new Domain.Entities.Alert
                            {
                                TenantId = asset.TenantId,
                                AssetId = asset.Id,
                                Title = $"High Risk Alert for {asset.Name}",
                                Description = $"Asset {asset.Name} has {highRiskConditions.Count} high-risk conditions detected in the last 24 hours",
                                Severity = "High", // Or "Critical" based on risk score
                                Status = "Active",
                                CreatedBy = "System"
                            };

                            await _unitOfWork.Alerts.AddAsync(alert);

                            _loggingService.LogWarning($"Created predictive alert for asset {asset.Name}",
                                new System.Collections.Generic.Dictionary<string, object>
                                {
                                    ["AssetId"] = asset.Id,
                                    ["AssetName"] = asset.Name,
                                    ["AlertId"] = alert.Id,
                                    ["TenantId"] = asset.TenantId,
                                    ["RiskConditionsCount"] = highRiskConditions.Count
                                });
                        }

                        // Check for failure patterns
                        var recentFailures = await _unitOfWork.AssetFailures
                            .GetQueryable()
                            .Where(af => af.AssetId == asset.Id && 
                                        af.FailureDate >= DateTime.UtcNow.AddDays(-7)) // Last 7 days
                            .ToListAsync();

                        if (recentFailures.Count >= 3) // More than 3 failures in a week
                        {
                            // Create a pattern alert
                            var patternAlert = new Domain.Entities.Alert
                            {
                                TenantId = asset.TenantId,
                                AssetId = asset.Id,
                                Title = $"Failure Pattern Alert for {asset.Name}",
                                Description = $"Asset {asset.Name} has experienced {recentFailures.Count} failures in the last 7 days",
                                Severity = "Medium",
                                Status = "Active",
                                CreatedBy = "System"
                            };

                            await _unitOfWork.Alerts.AddAsync(patternAlert);

                            _loggingService.LogWarning($"Created failure pattern alert for asset {asset.Name}",
                                new System.Collections.Generic.Dictionary<string, object>
                                {
                                    ["AssetId"] = asset.Id,
                                    ["AssetName"] = asset.Name,
                                    ["AlertId"] = patternAlert.Id,
                                    ["TenantId"] = asset.TenantId,
                                    ["FailureCount"] = recentFailures.Count
                                });
                        }
                    }
                    catch (Exception ex)
                    {
                        _loggingService.LogError(ex, $"Failed to evaluate predictive alerts for asset {asset.Id}",
                            new System.Collections.Generic.Dictionary<string, object>
                            {
                                ["AssetId"] = asset.Id,
                                ["TenantId"] = asset.TenantId
                            });
                    }
                }

                _logger.LogInformation($"Predictive alert evaluation job completed. Evaluated {assets.Count} assets");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during predictive alert evaluation");
                _loggingService.LogError(ex, "Predictive alert evaluation job failed");
            }
        }
    }
}