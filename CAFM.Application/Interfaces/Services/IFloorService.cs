using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Floor;

namespace CAFM.Application.Interfaces.Services
{
    public interface IFloorService
    {
        Task<IEnumerable<FloorResponseDto>> GetAllAsync();
        Task<FloorResponseDto?> GetByIdAsync(Guid id);
        Task<FloorResponseDto> CreateAsync(CreateFloorDto createDto);
        Task UpdateAsync(UpdateFloorDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
