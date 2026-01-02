using CAFM.Application.DTOs.SparePart;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface ISparePartService
    {
        Task<IEnumerable<SparePartResponseDto>> GetAllAsync();
        Task<SparePartResponseDto?> GetByIdAsync(Guid id);
        Task<SparePartResponseDto> CreateAsync(CreateSparePartDto createDto);
        Task UpdateAsync(UpdateSparePartDto updateDto);
        Task DeleteAsync(Guid id);
        Task<SparePartResponseDto?> GetByPartCodeAsync(string partCode);
        Task<IEnumerable<SparePartResponseDto>> GetActiveSparePartsAsync();
        Task<IEnumerable<SparePartResponseDto>> GetSparePartsByCategoryAsync(Guid categoryId);
    }
}