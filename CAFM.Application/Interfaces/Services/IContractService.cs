using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.DTOs.Contract;

namespace CAFM.Application.Interfaces.Services
{
    public interface IContractService
    {
        Task<IEnumerable<ContractResponseDto>> GetAllAsync();
        Task<ContractResponseDto?> GetByIdAsync(Guid id);
        Task<ContractResponseDto> CreateAsync(CreateContractDto createDto);
        Task UpdateAsync(UpdateContractDto updateDto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<ContractResponseDto>> GetByVendorIdAsync(Guid vendorId);
        Task<IEnumerable<ContractResponseDto>> GetByAssetIdAsync(Guid assetId);
        Task<IEnumerable<ContractResponseDto>> GetExpiringContractsAsync(int days);
        Task<ContractResponseDto?> GetByContractNumberAsync(string contractNumber);
        Task<IEnumerable<AssetResponseDto>> GetAssetsUnderContractAsync(Guid contractId);
    }
}