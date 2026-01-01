using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Asset;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAssetService
    {
        Task<IEnumerable<AssetResponseDto>> GetAllAsync();
        Task<AssetResponseDto?> GetByIdAsync(Guid id);
        Task<AssetResponseDto> CreateAsync(CreateAssetDto createDto);
        Task UpdateAsync(UpdateAssetDto updateDto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<AssetResponseDto>> GetAssetsByLocationAsync(Guid locationId);
        Task<IEnumerable<AssetResponseDto>> GetAssetsByCategoryAsync(Guid categoryId);
    }
}
