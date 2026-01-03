using AutoMapper;
using CAFM.Application.DTOs.PredictiveMaintenance;
using CAFM.Application.Interfaces.Repositories;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class PredictiveMaintenanceService : IPredictiveMaintenanceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAssetPredictiveSignalService _signalService;
        private readonly IAlertService _alertService;

        public PredictiveMaintenanceService(
            IUnitOfWork unitOfWork, 
            IMapper mapper,
            IAssetPredictiveSignalService signalService,
            IAlertService alertService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _signalService = signalService;
            _alertService = alertService;
        }

        public async Task EvaluateAndGenerateAlertsAsync()
        {
            // Get all active assets
            var assets = await _unitOfWork.AssetRepository.GetAllAsync();
            var activeAssets = assets.Where(a => a.Status == AssetStatus.Active);

            foreach (var asset in activeAssets)
            {
                // Evaluate risk for each asset
                var signal = await _signalService.EvaluateAssetRiskAsync(asset.Id);

                // Check for various conditions that warrant alerts
                var hasFrequentBreakdowns = await CheckFrequentBreakdownsAsync(asset.Id);
                var hasMTTRIncrease = await CheckMTTRIncreaseAsync(asset.Id);
                var hasSLABreachTrend = await CheckSLABreachTrendAsync(asset.Id);

                // Generate alerts based on conditions
                if (hasFrequentBreakdowns)
                {
                    await CreateAlertIfNotExists(asset.Id, "FrequentBreakdown", 
                        "Frequent Breakdown Alert", 
                        $"Asset {asset.Name} ({asset.AssetCode}) has experienced multiple breakdowns recently.", 
                        (int)AlertPriority.High);
                }

                if (hasMTTRIncrease)
                {
                    await CreateAlertIfNotExists(asset.Id, "MTTRIncrease", 
                        "MTTR Increase Alert", 
                        $"Asset {asset.Name} ({asset.AssetCode}) shows increasing Mean Time To Repair trend.", 
                        (int)AlertPriority.Medium);
                }

                if (hasSLABreachTrend)
                {
                    await CreateAlertIfNotExists(asset.Id, "SLABreachTrend", 
                        "SLA Breach Trend Alert", 
                        $"Asset {asset.Name} ({asset.AssetCode}) shows trend of SLA breaches.", 
                        (int)AlertPriority.High);
                }

                // High risk score alert
                if (signal.AssetRiskScore >= 80)
                {
                    await CreateAlertIfNotExists(asset.Id, "HighRisk", 
                        "High Risk Asset Alert", 
                        $"Asset {asset.Name} ({asset.AssetCode}) has a high risk score of {signal.AssetRiskScore}.", 
                        (int)AlertPriority.Critical);
                }
            }
        }

        private async Task CreateAlertIfNotExists(Guid assetId, string alertType, string title, string description, int priority)
        {
            // Check if an active alert of this type already exists for the asset
            var existingAlerts = await _unitOfWork.AlertRepository.GetByAssetIdAsync(assetId);
            var existingActiveAlert = existingAlerts
                .Where(a => a.AlertType == alertType && (AlertStatus)a.Status < AlertStatus.Resolved)
                .FirstOrDefault();

            if (existingActiveAlert == null)
            {
                var createAlertDto = new CreateAlertDto
                {
                    AssetId = assetId,
                    AlertType = alertType,
                    Title = title,
                    Description = description,
                    Priority = priority
                };

                await _alertService.CreateAsync(createAlertDto);
            }
        }

        public async Task<bool> CheckFrequentBreakdownsAsync(Guid assetId, int days = 30, int threshold = 3)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);
            var failures = await _unitOfWork.AssetFailureRepository.GetByAssetIdAsync(assetId);
            var recentFailures = failures.Where(f => f.FailureDate >= cutoffDate);

            return recentFailures.Count() >= threshold;
        }

        public async Task<bool> CheckMTTRIncreaseAsync(Guid assetId, int days = 90)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);
            var workOrders = await _unitOfWork.WorkOrderRepository.GetByAssetIdAsync(assetId);
            var recentWorkOrders = workOrders.Where(wo => 
                wo.CreatedDate >= cutoffDate && 
                wo.ClosedDate.HasValue && 
                wo.WorkOrderType == WorkOrderType.Breakdown);

            if (!recentWorkOrders.Any())
                return false;

            // Calculate MTTR for the recent period
            var recentMTTR = recentWorkOrders.Average(wo => (wo.ClosedDate.Value - wo.CreatedDate).TotalHours);

            // For comparison, calculate MTTR from an earlier period (e.g., 180-90 days ago)
            var earlierCutoffDate = DateTime.UtcNow.AddDays(-180);
            var earlierWorkOrders = workOrders.Where(wo =>
                wo.CreatedDate >= earlierCutoffDate &&
                wo.CreatedDate < cutoffDate &&
                wo.ClosedDate.HasValue &&
                wo.WorkOrderType == WorkOrderType.Breakdown);

            if (!earlierWorkOrders.Any())
                return false; // No earlier data to compare

            var earlierMTTR = earlierWorkOrders.Average(wo => (wo.ClosedDate.Value - wo.CreatedDate).TotalHours);

            // If recent MTTR is 20% higher than earlier MTTR, consider it an increase
            return recentMTTR > (earlierMTTR * 1.2);
        }

        public async Task<bool> CheckSLABreachTrendAsync(Guid assetId, int days = 90)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);
            var workOrders = await _unitOfWork.WorkOrderRepository.GetByAssetIdAsync(assetId);
            var recentWorkOrders = workOrders.Where(wo =>
                wo.CreatedDate >= cutoffDate &&
                wo.SLAStartTime.HasValue &&
                wo.SLAEndTime.HasValue);

            if (!recentWorkOrders.Any())
                return false;

            // Count SLA breaches (work orders that finished after SLA end time)
            var slaBreaches = recentWorkOrders.Count(wo =>
                wo.ClosedDate.HasValue &&
                wo.ClosedDate.Value > wo.SLAEndTime);

            // If more than 30% of work orders are SLA breaches, consider it a trend
            var breachPercentage = (double)slaBreaches / recentWorkOrders.Count();
            return breachPercentage > 0.3;
        }

        public async Task<IEnumerable<HighRiskAssetDto>> GetHighRiskAssetsAsync(int minRiskScore = 70)
        {
            return await _signalService.GetHighRiskAssetsAsync(minRiskScore);
        }

        public async Task<double> GetMTTFAverageAsync(Guid assetId)
        {
            var failures = await _unitOfWork.AssetFailureRepository.GetByAssetIdAsync(assetId);
            if (!failures.Any())
                return 0; // No failures, infinite MTTF

            // For simplicity, we'll calculate the average time between failures
            // This is a simplified approach - a more sophisticated approach would consider
            // the asset's operational hours/days
            var sortedFailures = failures.OrderBy(f => f.FailureDate).ToList();
            var totalDays = 0.0;
            var intervalCount = 0;

            for (int i = 1; i < sortedFailures.Count; i++)
            {
                var interval = (sortedFailures[i].FailureDate - sortedFailures[i - 1].FailureDate).TotalDays;
                totalDays += interval;
                intervalCount++;
            }

            return intervalCount > 0 ? totalDays / intervalCount : 0;
        }

        public async Task<double> GetMTTRAverageAsync(Guid assetId)
        {
            var workOrders = await _unitOfWork.WorkOrderRepository.GetByAssetIdAsync(assetId);
            var breakdownWorkOrders = workOrders.Where(wo =>
                wo.WorkOrderType == WorkOrderType.Breakdown &&
                wo.ClosedDate.HasValue);

            if (!breakdownWorkOrders.Any())
                return 0; // No breakdown work orders

            var totalRepairHours = breakdownWorkOrders.Sum(wo => 
                (wo.ClosedDate.Value - wo.CreatedDate).TotalHours);

            return totalRepairHours / breakdownWorkOrders.Count();
        }

        public async Task<int> GetFailureCountAsync(Guid assetId, int days = 30)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);
            var failures = await _unitOfWork.AssetFailureRepository.GetByAssetIdAsync(assetId);
            return failures.Count(f => f.FailureDate >= cutoffDate);
        }
    }
}