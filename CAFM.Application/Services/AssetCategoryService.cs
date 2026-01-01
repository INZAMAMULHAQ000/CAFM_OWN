using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.AssetCategory;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class AssetCategoryService : IAssetCategoryService
    {
        private readonly IRepository<AssetCategory> _repository;
        private readonly IMapper _mapper;

        public AssetCategoryService(IRepository<AssetCategory> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AssetCategoryResponseDto>> GetAllAsync()
        {
            var categories = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<AssetCategoryResponseDto>>(categories);
        }

        public async Task<AssetCategoryResponseDto?> GetByIdAsync(Guid id)
        {
            var category = await _repository.GetByIdAsync(id);
            return _mapper.Map<AssetCategoryResponseDto>(category);
        }

        public async Task<AssetCategoryResponseDto> CreateAsync(CreateAssetCategoryDto createDto)
        {
            var category = _mapper.Map<AssetCategory>(createDto);
            var createdCategory = await _repository.AddAsync(category);
            return _mapper.Map<AssetCategoryResponseDto>(createdCategory);
        }

        public async Task UpdateAsync(UpdateAssetCategoryDto updateDto)
        {
            var category = await _repository.GetByIdAsync(updateDto.Id);
            if (category == null) throw new KeyNotFoundException("AssetCategory not found");

            _mapper.Map(updateDto, category);
            await _repository.UpdateAsync(category);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
