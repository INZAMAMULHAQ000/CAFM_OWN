using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.ContractAsset;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class ContractAssetService : IContractAssetService
    {
        private readonly IContractAssetRepository _repository;
        private readonly IContractRepository _contractRepository;
        private readonly IRepository<Asset> _assetRepository;
        private readonly IMapper _mapper;

        public ContractAssetService(
            IContractAssetRepository repository,
            IContractRepository contractRepository,
            IRepository<Asset> assetRepository,
            IMapper mapper)
        {
            _repository = repository;
            _contractRepository = contractRepository;
            _assetRepository = assetRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ContractAssetResponseDto>> GetAllAsync()
        {
            var contractAssets = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<ContractAssetResponseDto>>(contractAssets);
            foreach (var dto in dtos)
            {
                await EnrichContractAssetDto(dto);
            }
            return dtos;
        }

        public async Task<ContractAssetResponseDto?> GetByIdAsync(Guid id)
        {
            var contractAsset = await _repository.GetByIdAsync(id);
            if (contractAsset == null) return null;

            var dto = _mapper.Map<ContractAssetResponseDto>(contractAsset);
            await EnrichContractAssetDto(dto);
            return dto;
        }

        public async Task<ContractAssetResponseDto> CreateAsync(CreateContractAssetDto createDto)
        {
            // Validate that Contract exists
            var contract = await _contractRepository.GetByIdAsync(createDto.ContractId);
            if (contract == null)
            {
                throw new InvalidOperationException($"Contract with ID {createDto.ContractId} does not exist.");
            }

            // Validate that Asset exists
            var asset = await _assetRepository.GetByIdAsync(createDto.AssetId);
            if (asset == null)
            {
                throw new InvalidOperationException($"Asset with ID {createDto.AssetId} does not exist.");
            }

            // Business rule: An Asset can be covered by only ONE active AMC at a time
            if (contract.ContractType == ContractType.AMC)
            {
                var activeContractAssets = await _repository.GetActiveContractAssetsByAssetIdAsync(createDto.AssetId);
                if (activeContractAssets.Any())
                {
                    var activeContractAsset = activeContractAssets.First();
                    var activeContract = await _contractRepository.GetByIdAsync(activeContractAsset.ContractId);
                    throw new InvalidOperationException($"Asset with ID {createDto.AssetId} is already covered by an active AMC contract (ID: {activeContract?.ContractNumber}).");
                }
            }

            // Additional validation: Ensure the contract is active
            if (!contract.IsActive)
            {
                throw new InvalidOperationException($"Cannot add asset to an inactive contract (ID: {createDto.ContractId}).");
            }

            var contractAsset = _mapper.Map<ContractAsset>(createDto);
            var createdContractAsset = await _repository.AddAsync(contractAsset);

            var dto = _mapper.Map<ContractAssetResponseDto>(createdContractAsset);
            await EnrichContractAssetDto(dto);
            return dto;
        }

        public async Task UpdateAsync(UpdateContractAssetDto updateDto)
        {
            var contractAsset = await _repository.GetByIdAsync(updateDto.Id);
            if (contractAsset == null) throw new KeyNotFoundException("ContractAsset not found");

            // Validate that Contract exists
            var contract = await _contractRepository.GetByIdAsync(updateDto.ContractId);
            if (contract == null)
            {
                throw new InvalidOperationException($"Contract with ID {updateDto.ContractId} does not exist.");
            }

            // Validate that Asset exists
            var asset = await _assetRepository.GetByIdAsync(updateDto.AssetId);
            if (asset == null)
            {
                throw new InvalidOperationException($"Asset with ID {updateDto.AssetId} does not exist.");
            }

            // Business rule: An Asset can be covered by only ONE active AMC at a time
            if (contract.ContractType == ContractType.AMC && 
                (contractAsset.ContractId != updateDto.ContractId || contractAsset.AssetId != updateDto.AssetId))
            {
                var activeContractAssets = await _repository.GetActiveContractAssetsByAssetIdAsync(updateDto.AssetId);
                if (activeContractAssets.Any(ca => ca.ContractId != updateDto.ContractId))
                {
                    var activeContractAsset = activeContractAssets.First();
                    var activeContract = await _contractRepository.GetByIdAsync(activeContractAsset.ContractId);
                    throw new InvalidOperationException($"Asset with ID {updateDto.AssetId} is already covered by an active AMC contract (ID: {activeContract?.ContractNumber}).");
                }
            }

            // Additional validation: Ensure the contract is active
            if (!contract.IsActive)
            {
                throw new InvalidOperationException($"Cannot update to an inactive contract (ID: {updateDto.ContractId}).");
            }

            _mapper.Map(updateDto, contractAsset);
            await _repository.UpdateAsync(contractAsset);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task<IEnumerable<ContractAssetResponseDto>> GetByContractIdAsync(Guid contractId)
        {
            var contractAssets = await _repository.GetByContractIdAsync(contractId);
            var dtos = _mapper.Map<IEnumerable<ContractAssetResponseDto>>(contractAssets);
            foreach (var dto in dtos)
            {
                await EnrichContractAssetDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<ContractAssetResponseDto>> GetByAssetIdAsync(Guid assetId)
        {
            var contractAssets = await _repository.GetByAssetIdAsync(assetId);
            var dtos = _mapper.Map<IEnumerable<ContractAssetResponseDto>>(contractAssets);
            foreach (var dto in dtos)
            {
                await EnrichContractAssetDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<ContractAssetResponseDto>> GetActiveContractAssetsByAssetIdAsync(Guid assetId)
        {
            var contractAssets = await _repository.GetActiveContractAssetsByAssetIdAsync(assetId);
            var dtos = _mapper.Map<IEnumerable<ContractAssetResponseDto>>(contractAssets);
            foreach (var dto in dtos)
            {
                await EnrichContractAssetDto(dto);
            }
            return dtos;
        }

        public async Task<Guid?> GetActiveVendorIdForAssetAsync(Guid assetId)
        {
            var activeContractAssets = await _repository.GetActiveContractAssetsByAssetIdAsync(assetId);
            if (!activeContractAssets.Any()) return null;

            var activeContractAsset = activeContractAssets.First();
            var contract = await _contractRepository.GetByIdAsync(activeContractAsset.ContractId);
            if (contract == null || contract.ContractType != ContractType.AMC) return null;

            return contract.VendorId;
        }

        private async Task EnrichContractAssetDto(ContractAssetResponseDto dto)
        {
            var contract = await _contractRepository.GetByIdAsync(dto.ContractId);
            dto.ContractNumber = contract?.ContractNumber ?? "Unknown";

            var asset = await _assetRepository.GetByIdAsync(dto.AssetId);
            dto.AssetName = asset?.Name ?? "Unknown";
        }
    }
}