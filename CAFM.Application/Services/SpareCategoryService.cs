using AutoMapper;
using CAFM.Application.DTOs.SpareCategory;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class SpareCategoryService : ISpareCategoryService
    {
        private readonly IRepository<SpareCategory> _repository;
        private readonly IMapper _mapper;

        public SpareCategoryService(IRepository<SpareCategory> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SpareCategoryResponseDto>> GetAllAsync()
        {
            var categories = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SpareCategoryResponseDto>>(categories);
        }

        public async Task<SpareCategoryResponseDto?> GetByIdAsync(Guid id)
        {
            var category = await _repository.GetByIdAsync(id);
            return _mapper.Map<SpareCategoryResponseDto>(category);
        }

        public async Task<SpareCategoryResponseDto> CreateAsync(CreateSpareCategoryDto createDto)
        {
            var existingCategory = await _repository.FindAsync(c => c.Code == createDto.Code);
            if (System.Linq.Enumerable.Any(existingCategory))
            {
                throw new InvalidOperationException($"Spare category with code {createDto.Code} already exists.");
            }

            var category = _mapper.Map<SpareCategory>(createDto);
            var createdCategory = await _repository.AddAsync(category);
            return _mapper.Map<SpareCategoryResponseDto>(createdCategory);
        }

        public async Task UpdateAsync(UpdateSpareCategoryDto updateDto)
        {
            var category = await _repository.GetByIdAsync(updateDto.Id);
            if (category == null) throw new KeyNotFoundException("Spare Category not found");

            // Check if code is being changed and if the new code already exists
            if (category.Code != updateDto.Code)
            {
                var existingCategory = await _repository.FindAsync(c => c.Code == updateDto.Code);
                if (System.Linq.Enumerable.Any(existingCategory))
                {
                    throw new InvalidOperationException($"Spare category with code {updateDto.Code} already exists.");
                }
            }

            _mapper.Map(updateDto, category);
            await _repository.UpdateAsync(category);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task<IEnumerable<SpareCategoryResponseDto>> GetActiveCategoriesAsync()
        {
            var categories = await _repository.FindAsync(c => c.IsActive);
            return _mapper.Map<IEnumerable<SpareCategoryResponseDto>>(categories);
        }
    }
}