using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.AssetWarranty;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAssetWarrantyService
    {
        Task<IEnumerable<AssetWarrantyResponseDto>> GetByAssetIdAsync(Guid assetId);
        Task<AssetWarrantyResponseDto?> GetByIdAsync(Guid id);
        Task<AssetWarrantyResponseDto> CreateAsync(CreateAssetWarrantyDto createDto);
        Task UpdateAsync(UpdateAssetWarrantyDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
