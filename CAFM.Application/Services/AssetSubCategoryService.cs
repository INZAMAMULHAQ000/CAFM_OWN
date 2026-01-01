using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.AssetSubCategory;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class AssetSubCategoryService : IAssetSubCategoryService
    {
        private readonly IRepository<AssetSubCategory> _repository;
        private readonly IMapper _mapper;

        public AssetSubCategoryService(IRepository<AssetSubCategory> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AssetSubCategoryResponseDto>> GetAllAsync()
        {
            var subCategories = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<AssetSubCategoryResponseDto>>(subCategories);
        }

        public async Task<AssetSubCategoryResponseDto?> GetByIdAsync(Guid id)
        {
            var subCategory = await _repository.GetByIdAsync(id);
            return _mapper.Map<AssetSubCategoryResponseDto>(subCategory);
        }

        public async Task<AssetSubCategoryResponseDto> CreateAsync(CreateAssetSubCategoryDto createDto)
        {
            var subCategory = _mapper.Map<AssetSubCategory>(createDto);
            var createdSubCategory = await _repository.AddAsync(subCategory);
            return _mapper.Map<AssetSubCategoryResponseDto>(createdSubCategory);
        }

        public async Task UpdateAsync(UpdateAssetSubCategoryDto updateDto)
        {
            var subCategory = await _repository.GetByIdAsync(updateDto.Id);
            if (subCategory == null) throw new KeyNotFoundException("AssetSubCategory not found");

            _mapper.Map(updateDto, subCategory);
            await _repository.UpdateAsync(subCategory);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
