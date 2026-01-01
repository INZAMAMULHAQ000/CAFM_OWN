using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class AssetService : IAssetService
    {
        private readonly IRepository<Asset> _repository;
        private readonly IRepository<AssetCategory> _categoryRepository;
        private readonly IRepository<AssetSubCategory> _subCategoryRepository;
        private readonly IRepository<Location> _locationRepository;
        private readonly IMapper _mapper;

        public AssetService(
            IRepository<Asset> repository, 
            IRepository<AssetCategory> categoryRepository,
            IRepository<AssetSubCategory> subCategoryRepository,
            IRepository<Location> locationRepository,
            IMapper mapper)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
            _subCategoryRepository = subCategoryRepository;
            _locationRepository = locationRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AssetResponseDto>> GetAllAsync()
        {
            var assets = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<AssetResponseDto>>(assets);
            foreach (var dto in dtos)
            {
                await EnrichAssetDto(dto);
            }
            return dtos;
        }

        public async Task<AssetResponseDto?> GetByIdAsync(Guid id)
        {
            var asset = await _repository.GetByIdAsync(id);
            if (asset == null) return null;
            
            var dto = _mapper.Map<AssetResponseDto>(asset);
            await EnrichAssetDto(dto);
            return dto;
        }

        public async Task<AssetResponseDto> CreateAsync(CreateAssetDto createDto)
        {
            // Check uniqueness of AssetCode
            var existing = await _repository.FindAsync(a => a.AssetCode == createDto.AssetCode);
            if (System.Linq.Enumerable.Any(existing))
            {
                throw new InvalidOperationException($"Asset with code {createDto.AssetCode} already exists.");
            }

            var asset = _mapper.Map<Asset>(createDto);
            var createdAsset = await _repository.AddAsync(asset);
            
            var dto = _mapper.Map<AssetResponseDto>(createdAsset);
            await EnrichAssetDto(dto);
            return dto;
        }

        public async Task UpdateAsync(UpdateAssetDto updateDto)
        {
            var asset = await _repository.GetByIdAsync(updateDto.Id);
            if (asset == null) throw new KeyNotFoundException("Asset not found");

            // Check uniqueness of AssetCode if changed
            if (asset.AssetCode != updateDto.AssetCode)
            {
                 var existing = await _repository.FindAsync(a => a.AssetCode == updateDto.AssetCode);
                 if (System.Linq.Enumerable.Any(existing))
                 {
                     throw new InvalidOperationException($"Asset with code {updateDto.AssetCode} already exists.");
                 }
            }

            _mapper.Map(updateDto, asset);
            await _repository.UpdateAsync(asset);
        }

        public async Task DeleteAsync(Guid id)
        {
            // TODO: Check if asset is linked to WorkOrders
            // if (await _workOrderRepository.HasWorkOrders(id)) throw ...

            await _repository.SoftDeleteAsync(id);
        }

        public async Task<IEnumerable<AssetResponseDto>> GetAssetsByLocationAsync(Guid locationId)
        {
            var assets = await _repository.FindAsync(a => a.LocationId == locationId);
            var dtos = _mapper.Map<IEnumerable<AssetResponseDto>>(assets);
            foreach (var dto in dtos)
            {
                await EnrichAssetDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<AssetResponseDto>> GetAssetsByCategoryAsync(Guid categoryId)
        {
            var assets = await _repository.FindAsync(a => a.AssetCategoryId == categoryId);
            var dtos = _mapper.Map<IEnumerable<AssetResponseDto>>(assets);
            foreach (var dto in dtos)
            {
                await EnrichAssetDto(dto);
            }
            return dtos;
        }

        private async Task EnrichAssetDto(AssetResponseDto dto)
        {
            // In a real scenario, we might use Include() in repository to fetch related data,
            // or use ProjectTo<>() from AutoMapper.
            // For now, I'll fetch names manually to ensure response is complete without changing generic repository.
            // Optimally, GenericRepository should support Includes.

            var category = await _categoryRepository.GetByIdAsync(dto.AssetCategoryId);
            dto.AssetCategoryName = category?.Name ?? "Unknown";

            if (dto.AssetSubCategoryId.HasValue)
            {
                var subCategory = await _subCategoryRepository.GetByIdAsync(dto.AssetSubCategoryId.Value);
                dto.AssetSubCategoryName = subCategory?.Name;
            }

            var location = await _locationRepository.GetByIdAsync(dto.LocationId);
            dto.LocationName = location?.Name ?? "Unknown";

            // Generate QR Code URL
            dto.QrCodeUrl = $"https://cafm-system.com/assets/{dto.Id}";
        }
    }
}
