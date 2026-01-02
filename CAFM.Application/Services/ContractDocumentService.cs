using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.ContractDocument;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class ContractDocumentService : IContractDocumentService
    {
        private readonly IContractDocumentRepository _repository;
        private readonly IContractRepository _contractRepository;
        private readonly IMapper _mapper;

        public ContractDocumentService(
            IContractDocumentRepository repository,
            IContractRepository contractRepository,
            IMapper mapper)
        {
            _repository = repository;
            _contractRepository = contractRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ContractDocumentResponseDto>> GetAllAsync()
        {
            var contractDocuments = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<ContractDocumentResponseDto>>(contractDocuments);
            foreach (var dto in dtos)
            {
                await EnrichContractDocumentDto(dto);
            }
            return dtos;
        }

        public async Task<ContractDocumentResponseDto?> GetByIdAsync(Guid id)
        {
            var contractDocument = await _repository.GetByIdAsync(id);
            if (contractDocument == null) return null;

            var dto = _mapper.Map<ContractDocumentResponseDto>(contractDocument);
            await EnrichContractDocumentDto(dto);
            return dto;
        }

        public async Task<ContractDocumentResponseDto> CreateAsync(CreateContractDocumentDto createDto)
        {
            // Validate that Contract exists
            var contract = await _contractRepository.GetByIdAsync(createDto.ContractId);
            if (contract == null)
            {
                throw new InvalidOperationException($"Contract with ID {createDto.ContractId} does not exist.");
            }

            var contractDocument = _mapper.Map<ContractDocument>(createDto);
            var createdContractDocument = await _repository.AddAsync(contractDocument);

            var dto = _mapper.Map<ContractDocumentResponseDto>(createdContractDocument);
            await EnrichContractDocumentDto(dto);
            return dto;
        }

        public async Task UpdateAsync(UpdateContractDocumentDto updateDto)
        {
            var contractDocument = await _repository.GetByIdAsync(updateDto.Id);
            if (contractDocument == null) throw new KeyNotFoundException("ContractDocument not found");

            // Validate that Contract exists
            var contract = await _contractRepository.GetByIdAsync(updateDto.ContractId);
            if (contract == null)
            {
                throw new InvalidOperationException($"Contract with ID {updateDto.ContractId} does not exist.");
            }

            _mapper.Map(updateDto, contractDocument);
            await _repository.UpdateAsync(contractDocument);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task<IEnumerable<ContractDocumentResponseDto>> GetByContractIdAsync(Guid contractId)
        {
            var contractDocuments = await _repository.GetByContractIdAsync(contractId);
            var dtos = _mapper.Map<IEnumerable<ContractDocumentResponseDto>>(contractDocuments);
            foreach (var dto in dtos)
            {
                await EnrichContractDocumentDto(dto);
            }
            return dtos;
        }

        public async Task<string> UploadDocumentAsync(Guid contractId, string fileName, string fileUrl)
        {
            // Validate that Contract exists
            var contract = await _contractRepository.GetByIdAsync(contractId);
            if (contract == null)
            {
                throw new InvalidOperationException($"Contract with ID {contractId} does not exist.");
            }

            var createDto = new CreateContractDocumentDto
            {
                ContractId = contractId,
                FileName = fileName,
                FileUrl = fileUrl
            };

            var contractDocument = _mapper.Map<ContractDocument>(createDto);
            var createdContractDocument = await _repository.AddAsync(contractDocument);

            var dto = _mapper.Map<ContractDocumentResponseDto>(createdContractDocument);
            await EnrichContractDocumentDto(dto);
            
            return dto.FileUrl;
        }

        public async Task<byte[]> GetDocumentAsync(Guid documentId)
        {
            var contractDocument = await _repository.GetByIdAsync(documentId);
            if (contractDocument == null) 
                throw new KeyNotFoundException($"Contract document with ID {documentId} not found.");

            // In a real implementation, we would retrieve the document from storage
            // For now, we'll return an empty byte array as a placeholder
            return new byte[0];
        }

        private async Task EnrichContractDocumentDto(ContractDocumentResponseDto dto)
        {
            var contract = await _contractRepository.GetByIdAsync(dto.ContractId);
            dto.ContractNumber = contract?.ContractNumber ?? "Unknown";
        }
    }
}