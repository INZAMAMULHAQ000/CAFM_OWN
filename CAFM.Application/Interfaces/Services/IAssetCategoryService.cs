using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.AssetCategory;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAssetCategoryService
    {
        Task<IEnumerable<AssetCategoryResponseDto>> GetAllAsync();
        Task<AssetCategoryResponseDto?> GetByIdAsync(Guid id);
        Task<AssetCategoryResponseDto> CreateAsync(CreateAssetCategoryDto createDto);
        Task UpdateAsync(UpdateAssetCategoryDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
