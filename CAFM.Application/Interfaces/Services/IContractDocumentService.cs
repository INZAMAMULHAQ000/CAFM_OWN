using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.ContractDocument;

namespace CAFM.Application.Interfaces.Services
{
    public interface IContractDocumentService
    {
        Task<IEnumerable<ContractDocumentResponseDto>> GetAllAsync();
        Task<ContractDocumentResponseDto?> GetByIdAsync(Guid id);
        Task<ContractDocumentResponseDto> CreateAsync(CreateContractDocumentDto createDto);
        Task UpdateAsync(UpdateContractDocumentDto updateDto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<ContractDocumentResponseDto>> GetByContractIdAsync(Guid contractId);
        Task<string> UploadDocumentAsync(Guid contractId, string fileName, string fileUrl);
        Task<byte[]> GetDocumentAsync(Guid documentId);
    }
}