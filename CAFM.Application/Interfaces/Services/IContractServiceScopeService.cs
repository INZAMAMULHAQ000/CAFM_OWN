



using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.ContractServiceScope;

namespace CAFM.Application.Interfaces.Services
{
    public interface IContractServiceScopeService
    {
        Task<IEnumerable<ContractServiceScopeResponseDto>> GetAllAsync();
        Task<ContractServiceScopeResponseDto?> GetByIdAsync(Guid id);
        Task<ContractServiceScopeResponseDto> CreateAsync(CreateContractServiceScopeDto createDto);
        Task UpdateAsync(UpdateContractServiceScopeDto updateDto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<ContractServiceScopeResponseDto>> GetByContractIdAsync(Guid contractId);
    }
}