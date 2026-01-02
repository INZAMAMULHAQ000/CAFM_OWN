using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.ContractAsset;

namespace CAFM.Application.Interfaces.Services
{
    public interface IContractAssetService
    {
        Task<IEnumerable<ContractAssetResponseDto>> GetAllAsync();
        Task<ContractAssetResponseDto?> GetByIdAsync(Guid id);
        Task<ContractAssetResponseDto> CreateAsync(CreateContractAssetDto createDto);
        Task UpdateAsync(UpdateContractAssetDto updateDto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<ContractAssetResponseDto>> GetByContractIdAsync(Guid contractId);
        Task<IEnumerable<ContractAssetResponseDto>> GetByAssetIdAsync(Guid assetId);
        Task<IEnumerable<ContractAssetResponseDto>> GetActiveContractAssetsByAssetIdAsync(Guid assetId);
        Task<Guid?> GetActiveVendorIdForAssetAsync(Guid assetId);
    }
}