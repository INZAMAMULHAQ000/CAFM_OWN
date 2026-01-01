using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Building;

namespace CAFM.Application.Interfaces.Services
{
    public interface IBuildingService
    {
        Task<IEnumerable<BuildingResponseDto>> GetAllAsync();
        Task<BuildingResponseDto?> GetByIdAsync(Guid id);
        Task<BuildingResponseDto> CreateAsync(CreateBuildingDto createDto);
        Task UpdateAsync(UpdateBuildingDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
