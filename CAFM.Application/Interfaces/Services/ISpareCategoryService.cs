using CAFM.Application.DTOs.SpareCategory;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface ISpareCategoryService
    {
        Task<IEnumerable<SpareCategoryResponseDto>> GetAllAsync();
        Task<SpareCategoryResponseDto?> GetByIdAsync(Guid id);
        Task<SpareCategoryResponseDto> CreateAsync(CreateSpareCategoryDto createDto);
        Task UpdateAsync(UpdateSpareCategoryDto updateDto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<SpareCategoryResponseDto>> GetActiveCategoriesAsync();
    }
}