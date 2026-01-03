using CAFM.Application.DTOs.PredictiveMaintenance;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IPredictiveMaintenanceService
    {
        // Rules engine methods
        Task EvaluateAndGenerateAlertsAsync();
        Task<bool> CheckFrequentBreakdownsAsync(Guid assetId, int days = 30, int threshold = 3);
        Task<bool> CheckMTTRIncreaseAsync(Guid assetId, int days = 90);
        Task<bool> CheckSLABreachTrendAsync(Guid assetId, int days = 90);
        
        // Analytics methods
        Task<IEnumerable<HighRiskAssetDto>> GetHighRiskAssetsAsync(int minRiskScore = 70);
        Task<double> GetMTTFAverageAsync(Guid assetId);
        Task<double> GetMTTRAverageAsync(Guid assetId);
        Task<int> GetFailureCountAsync(Guid assetId, int days = 30);
    }
}