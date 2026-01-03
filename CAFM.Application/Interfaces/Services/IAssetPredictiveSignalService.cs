using CAFM.Application.DTOs.PredictiveMaintenance;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAssetPredictiveSignalService
    {
        Task<AssetPredictiveSignalDto> GetByIdAsync(Guid id);
        Task<IEnumerable<AssetPredictiveSignalDto>> GetAllAsync();
        Task<IEnumerable<AssetPredictiveSignalDto>> GetByAssetIdAsync(Guid assetId);
        Task<AssetPredictiveSignalDto> GetLatestByAssetIdAsync(Guid assetId);
        Task<AssetPredictiveSignalDto> CreateAsync(CreateAssetPredictiveSignalDto dto);
        Task<AssetPredictiveSignalDto> UpdateAsync(UpdateAssetPredictiveSignalDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<HighRiskAssetDto>> GetHighRiskAssetsAsync(int minRiskScore = 70);
        Task<AssetPredictiveSignalDto> EvaluateAssetRiskAsync(Guid assetId);
    }
}