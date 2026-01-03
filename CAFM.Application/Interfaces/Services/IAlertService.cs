using CAFM.Application.DTOs.PredictiveMaintenance;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAlertService
    {
        Task<AlertDto> GetByIdAsync(Guid id);
        Task<IEnumerable<AlertDto>> GetAllAsync();
        Task<IEnumerable<AlertDto>> GetByAssetIdAsync(Guid assetId);
        Task<IEnumerable<AlertDto>> GetByPriorityAsync(int priority);
        Task<IEnumerable<AlertDto>> GetByStatusAsync(int status);
        Task<AlertDto> CreateAsync(CreateAlertDto dto);
        Task<AlertDto> UpdateAsync(UpdateAlertDto dto);
        Task<AlertDto> ResolveAsync(ResolveAlertDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<AlertDto>> GetActiveAlertsAsync();
        Task<IEnumerable<AlertDto>> GetUnresolvedAlertsAsync();
    }
}