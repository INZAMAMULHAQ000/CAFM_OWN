using CAFM.Application.DTOs.Status;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IStatusService
    {
        Task<StatusResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<StatusResponseDto>> GetAllAsync();
        Task<StatusResponseDto> CreateAsync(CreateStatusDto createDto);
        Task UpdateAsync(UpdateStatusDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
