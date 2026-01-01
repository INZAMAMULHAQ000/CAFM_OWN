using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.AssetDocument;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAssetDocumentService
    {
        Task<IEnumerable<AssetDocumentResponseDto>> GetByAssetIdAsync(Guid assetId);
        Task<AssetDocumentResponseDto?> GetByIdAsync(Guid id);
        Task<AssetDocumentResponseDto> CreateAsync(CreateAssetDocumentDto createDto);
        Task UpdateAsync(UpdateAssetDocumentDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
