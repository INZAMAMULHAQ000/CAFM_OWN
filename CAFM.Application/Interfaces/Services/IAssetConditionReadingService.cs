using CAFM.Application.DTOs.PredictiveMaintenance;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAssetConditionReadingService
    {
        Task<AssetConditionReadingDto> GetByIdAsync(Guid id);
        Task<IEnumerable<AssetConditionReadingDto>> GetAllAsync();
        Task<IEnumerable<AssetConditionReadingDto>> GetByAssetIdAsync(Guid assetId);
        Task<IEnumerable<AssetConditionReadingDto>> GetByAssetIdAndParameterAsync(Guid assetId, string parameter);
        Task<IEnumerable<AssetConditionReadingDto>> GetByAssetIdAndDateRangeAsync(Guid assetId, DateTime startDate, DateTime endDate);
        Task<AssetConditionReadingDto> CreateAsync(CreateAssetConditionReadingDto dto);
        Task<AssetConditionReadingDto> UpdateAsync(UpdateAssetConditionReadingDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<double> GetLatestValueByAssetIdAndParameterAsync(Guid assetId, string parameter);
    }
}