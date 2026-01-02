using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.ContractServiceScope;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class ContractServiceScopeService : IContractServiceScopeService
    {
        private readonly IContractServiceScopeRepository _repository;
        private readonly IContractRepository _contractRepository;
        private readonly IMapper _mapper;

        public ContractServiceScopeService(
            IContractServiceScopeRepository repository,
            IContractRepository contractRepository,
            IMapper mapper)
        {
            _repository = repository;
            _contractRepository = contractRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ContractServiceScopeResponseDto>> GetAllAsync()
        {
            var contractServiceScopes = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<ContractServiceScopeResponseDto>>(contractServiceScopes);
            foreach (var dto in dtos)
            {
                await EnrichContractServiceScopeDto(dto);
            }
            return dtos;
        }

        public async Task<ContractServiceScopeResponseDto?> GetByIdAsync(Guid id)
        {
            var contractServiceScope = await _repository.GetByIdAsync(id);
            if (contractServiceScope == null) return null;

            var dto = _mapper.Map<ContractServiceScopeResponseDto>(contractServiceScope);
            await EnrichContractServiceScopeDto(dto);
            return dto;
        }

        public async Task<ContractServiceScopeResponseDto> CreateAsync(CreateContractServiceScopeDto createDto)
        {
            // Validate that Contract exists
            var contract = await _contractRepository.GetByIdAsync(createDto.ContractId);
            if (contract == null)
            {
                throw new InvalidOperationException($"Contract with ID {createDto.ContractId} does not exist.");
            }

            var contractServiceScope = _mapper.Map<ContractServiceScope>(createDto);
            var createdContractServiceScope = await _repository.AddAsync(contractServiceScope);

            var dto = _mapper.Map<ContractServiceScopeResponseDto>(createdContractServiceScope);
            await EnrichContractServiceScopeDto(dto);
            return dto;
        }

        public async Task UpdateAsync(UpdateContractServiceScopeDto updateDto)
        {
            var contractServiceScope = await _repository.GetByIdAsync(updateDto.Id);
            if (contractServiceScope == null) throw new KeyNotFoundException("ContractServiceScope not found");

            // Validate that Contract exists
            var contract = await _contractRepository.GetByIdAsync(updateDto.ContractId);
            if (contract == null)
            {
                throw new InvalidOperationException($"Contract with ID {updateDto.ContractId} does not exist.");
            }

            _mapper.Map(updateDto, contractServiceScope);
            await _repository.UpdateAsync(contractServiceScope);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task<IEnumerable<ContractServiceScopeResponseDto>> GetByContractIdAsync(Guid contractId)
        {
            var contractServiceScopes = await _repository.GetByContractIdAsync(contractId);
            var dtos = _mapper.Map<IEnumerable<ContractServiceScopeResponseDto>>(contractServiceScopes);
            foreach (var dto in dtos)
            {
                await EnrichContractServiceScopeDto(dto);
            }
            return dtos;
        }

        private async Task EnrichContractServiceScopeDto(ContractServiceScopeResponseDto dto)
        {
            var contract = await _contractRepository.GetByIdAsync(dto.ContractId);
            dto.ContractNumber = contract?.ContractNumber ?? "Unknown";
        }
    }
}