using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.AssetSubCategory;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAssetSubCategoryService
    {
        Task<IEnumerable<AssetSubCategoryResponseDto>> GetAllAsync();
        Task<AssetSubCategoryResponseDto?> GetByIdAsync(Guid id);
        Task<AssetSubCategoryResponseDto> CreateAsync(CreateAssetSubCategoryDto createDto);
        Task UpdateAsync(UpdateAssetSubCategoryDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
