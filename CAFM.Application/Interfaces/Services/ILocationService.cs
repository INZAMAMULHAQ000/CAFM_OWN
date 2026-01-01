using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Location;

namespace CAFM.Application.Interfaces.Services
{
    public interface ILocationService
    {
        Task<IEnumerable<LocationResponseDto>> GetAllAsync();
        Task<LocationResponseDto?> GetByIdAsync(Guid id);
        Task<LocationResponseDto> CreateAsync(CreateLocationDto createDto);
        Task UpdateAsync(UpdateLocationDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
