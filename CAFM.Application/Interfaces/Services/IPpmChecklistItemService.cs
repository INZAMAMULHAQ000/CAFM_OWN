using System;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Ppm;

namespace CAFM.Application.Interfaces.Services
{
    public interface IPpmChecklistItemService
    {
        Task<PpmChecklistItemResponseDto> AddAsync(Guid ppmPlanId, CreatePpmChecklistItemDto dto);
        Task UpdateAsync(UpdatePpmChecklistItemDto dto);
        Task DeleteAsync(Guid id);
    }
}
