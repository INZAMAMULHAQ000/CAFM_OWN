using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.DTOs.Contract;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class ContractService : IContractService
    {
        private readonly IContractRepository _repository;
        private readonly IVendorRepository _vendorRepository;
        private readonly IContractAssetRepository _contractAssetRepository;
        private readonly IRepository<Asset> _assetRepository;
        private readonly IRepository<AssetCategory> _assetCategoryRepository;
        private readonly IRepository<AssetSubCategory> _assetSubCategoryRepository;
        private readonly IRepository<Location> _locationRepository;
        private readonly IMapper _mapper;

        public ContractService(
            IContractRepository repository, 
            IVendorRepository vendorRepository, 
            IContractAssetRepository contractAssetRepository,
            IRepository<Asset> assetRepository,
            IRepository<AssetCategory> assetCategoryRepository,
            IRepository<AssetSubCategory> assetSubCategoryRepository,
            IRepository<Location> locationRepository,
            IMapper mapper)
        {
            _repository = repository;
            _vendorRepository = vendorRepository;
            _contractAssetRepository = contractAssetRepository;
            _assetRepository = assetRepository;
            _assetCategoryRepository = assetCategoryRepository;
            _assetSubCategoryRepository = assetSubCategoryRepository;
            _locationRepository = locationRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ContractResponseDto>> GetAllAsync()
        {
            var contracts = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<ContractResponseDto>>(contracts);
            foreach (var dto in dtos)
            {
                await EnrichContractDto(dto);
            }
            return dtos;
        }

        public async Task<ContractResponseDto?> GetByIdAsync(Guid id)
        {
            var contract = await _repository.GetByIdAsync(id);
            if (contract == null) return null;

            var dto = _mapper.Map<ContractResponseDto>(contract);
            await EnrichContractDto(dto);
            return dto;
        }

        public async Task<ContractResponseDto> CreateAsync(CreateContractDto createDto)
        {
            // Check uniqueness of ContractNumber
            var existing = await _repository.GetByContractNumberAsync(createDto.ContractNumber);
            if (existing != null)
            {
                throw new InvalidOperationException($"Contract with number {createDto.ContractNumber} already exists.");
            }

            // Validate that Vendor exists
            var vendor = await _vendorRepository.GetByIdAsync(createDto.VendorId);
            if (vendor == null)
            {
                throw new InvalidOperationException($"Vendor with ID {createDto.VendorId} does not exist.");
            }

            // Validate that EndDate >= StartDate
            if (createDto.EndDate < createDto.StartDate)
            {
                throw new InvalidOperationException("Contract EndDate must be greater than or equal to StartDate.");
            }

            var contract = _mapper.Map<Contract>(createDto);
            var createdContract = await _repository.AddAsync(contract);

            var dto = _mapper.Map<ContractResponseDto>(createdContract);
            await EnrichContractDto(dto);
            return dto;
        }

        public async Task UpdateAsync(UpdateContractDto updateDto)
        {
            var contract = await _repository.GetByIdAsync(updateDto.Id);
            if (contract == null) throw new KeyNotFoundException("Contract not found");

            // Check uniqueness of ContractNumber if changed
            if (contract.ContractNumber != updateDto.ContractNumber)
            {
                var existing = await _repository.GetByContractNumberAsync(updateDto.ContractNumber);
                if (existing != null)
                {
                    throw new InvalidOperationException($"Contract with number {updateDto.ContractNumber} already exists.");
                }
            }

            // Validate that Vendor exists
            var vendor = await _vendorRepository.GetByIdAsync(updateDto.VendorId);
            if (vendor == null)
            {
                throw new InvalidOperationException($"Vendor with ID {updateDto.VendorId} does not exist.");
            }

            // Validate that EndDate >= StartDate
            if (updateDto.EndDate < updateDto.StartDate)
            {
                throw new InvalidOperationException("Contract EndDate must be greater than or equal to StartDate.");
            }

            _mapper.Map(updateDto, contract);
            await _repository.UpdateAsync(contract);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task<IEnumerable<ContractResponseDto>> GetByVendorIdAsync(Guid vendorId)
        {
            var contracts = await _repository.GetByVendorIdAsync(vendorId);
            var dtos = _mapper.Map<IEnumerable<ContractResponseDto>>(contracts);
            foreach (var dto in dtos)
            {
                await EnrichContractDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<ContractResponseDto>> GetByAssetIdAsync(Guid assetId)
        {
            var contracts = await _repository.GetByAssetIdAsync(assetId);
            var dtos = _mapper.Map<IEnumerable<ContractResponseDto>>(contracts);
            foreach (var dto in dtos)
            {
                await EnrichContractDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<ContractResponseDto>> GetExpiringContractsAsync(int days)
        {
            var contracts = await _repository.GetExpiringContractsAsync(days);
            var dtos = _mapper.Map<IEnumerable<ContractResponseDto>>(contracts);
            foreach (var dto in dtos)
            {
                await EnrichContractDto(dto);
            }
            return dtos;
        }

        public async Task<ContractResponseDto?> GetByContractNumberAsync(string contractNumber)
        {
            var contract = await _repository.GetByContractNumberAsync(contractNumber);
            if (contract == null) return null;

            var dto = _mapper.Map<ContractResponseDto>(contract);
            await EnrichContractDto(dto);
            return dto;
        }

        public async Task<IEnumerable<AssetResponseDto>> GetAssetsUnderContractAsync(Guid contractId)
        {
            // Get all ContractAssets for the given contract
            var contractAssetList = await _contractAssetRepository.GetByContractIdAsync(contractId);
            var assetIds = contractAssetList.Select(ca => ca.AssetId).ToList();
            
            // Now get the actual assets
            var assets = new List<Asset>();
            foreach (var assetId in assetIds)
            {
                var asset = await _assetRepository.GetByIdAsync(assetId);
                if (asset != null) assets.Add(asset);
            }
            
            var dtos = _mapper.Map<IEnumerable<AssetResponseDto>>(assets);
            foreach (var dto in dtos)
            {
                // Enrich asset DTOs with additional information
                var category = await _assetCategoryRepository.GetByIdAsync(dto.AssetCategoryId);
                dto.AssetCategoryName = category?.Name ?? "Unknown";
                
                if (dto.AssetSubCategoryId.HasValue)
                {
                    var subCategory = await _assetSubCategoryRepository.GetByIdAsync(dto.AssetSubCategoryId.Value);
                    dto.AssetSubCategoryName = subCategory?.Name;
                }
                
                var location = await _locationRepository.GetByIdAsync(dto.LocationId);
                dto.LocationName = location?.Name ?? "Unknown";
            }
            
            return dtos;
        }

        private async Task EnrichContractDto(ContractResponseDto dto)
        {
            var vendor = await _vendorRepository.GetByIdAsync(dto.VendorId);
            dto.VendorName = vendor?.Name ?? "Unknown";
        }
    }
}