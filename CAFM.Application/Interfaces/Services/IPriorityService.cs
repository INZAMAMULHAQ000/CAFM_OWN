using CAFM.Application.DTOs.Priority;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IPriorityService
    {
        Task<PriorityResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<PriorityResponseDto>> GetAllAsync();
        Task<PriorityResponseDto> CreateAsync(CreatePriorityDto createDto);
        Task UpdateAsync(UpdatePriorityDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
