using CAFM.Application.DTOs.PredictiveMaintenance;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAssetFailureService
    {
        Task<AssetFailureDto> GetByIdAsync(Guid id);
        Task<IEnumerable<AssetFailureDto>> GetAllAsync();
        Task<IEnumerable<AssetFailureDto>> GetByAssetIdAsync(Guid assetId);
        Task<IEnumerable<AssetFailureDto>> GetByWorkOrderIdAsync(Guid workOrderId);
        Task<AssetFailureDto> CreateAsync(CreateAssetFailureDto dto);
        Task<AssetFailureDto> UpdateAsync(UpdateAssetFailureDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<FailureHistoryDto>> GetFailureHistoryByAssetIdAsync(Guid assetId);
    }
}