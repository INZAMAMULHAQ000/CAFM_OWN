using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Ppm;

namespace CAFM.Application.Interfaces.Services
{
    public interface IPpmService
    {
        Task<PpmPlanResponseDto> CreatePlanAsync(CreatePpmPlanDto dto);
        Task UpdatePlanAsync(UpdatePpmPlanDto dto);
        Task DeletePlanAsync(Guid id);
        Task<PpmPlanResponseDto?> GetPlanByIdAsync(Guid id);
        Task<IEnumerable<PpmPlanResponseDto>> GetAllActivePlansAsync();
        
        Task GenerateSchedulesAsync(Guid ppmPlanId);
        Task TriggerWorkOrderAsync(Guid ppmScheduleId);
        Task<IEnumerable<PpmScheduleResponseDto>> GetUpcomingSchedulesAsync(int days);
        Task ProcessDueSchedulesAsync(); // For background job
        Task<PpmComplianceReportDto> GetComplianceReportAsync();
    }
}
