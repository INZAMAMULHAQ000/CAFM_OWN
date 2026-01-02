using AutoMapper;
using CAFM.Application.DTOs.SparePart;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class SparePartService : ISparePartService
    {
        private readonly ISparePartRepository _repository;
        private readonly ISpareCategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public SparePartService(ISparePartRepository repository, ISpareCategoryRepository categoryRepository, IMapper mapper)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SparePartResponseDto>> GetAllAsync()
        {
            var spareParts = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<SparePartResponseDto>>(spareParts);
            foreach (var dto in dtos)
            {
                await EnrichSparePartDto(dto);
            }
            return dtos;
        }

        public async Task<SparePartResponseDto?> GetByIdAsync(Guid id)
        {
            var sparePart = await _repository.GetByIdAsync(id);
            if (sparePart == null) return null;
            
            var dto = _mapper.Map<SparePartResponseDto>(sparePart);
            await EnrichSparePartDto(dto);
            return dto;
        }

        public async Task<SparePartResponseDto> CreateAsync(CreateSparePartDto createDto)
        {
            // Check if PartCode already exists
            var existingSparePart = await _repository.GetByPartCodeAsync(createDto.PartCode);
            if (existingSparePart != null)
            {
                throw new InvalidOperationException($"Spare part with code {createDto.PartCode} already exists.");
            }

            // Check if category exists
            var category = await _categoryRepository.GetByIdAsync(createDto.SpareCategoryId);
            if (category == null) throw new KeyNotFoundException("Spare Category not found");

            var sparePart = _mapper.Map<SparePart>(createDto);
            var createdSparePart = await _repository.AddAsync(sparePart);
            
            var dto = _mapper.Map<SparePartResponseDto>(createdSparePart);
            await EnrichSparePartDto(dto);
            return dto;
        }

        public async Task UpdateAsync(UpdateSparePartDto updateDto)
        {
            var sparePart = await _repository.GetByIdAsync(updateDto.Id);
            if (sparePart == null) throw new KeyNotFoundException("Spare Part not found");

            // Check if PartCode is being changed and if the new code already exists
            if (sparePart.PartCode != updateDto.PartCode)
            {
                var existingSparePart = await _repository.GetByPartCodeAsync(updateDto.PartCode);
                if (existingSparePart != null)
                {
                    throw new InvalidOperationException($"Spare part with code {updateDto.PartCode} already exists.");
                }
            }

            // Check if category exists
            var category = await _categoryRepository.GetByIdAsync(updateDto.SpareCategoryId);
            if (category == null) throw new KeyNotFoundException("Spare Category not found");

            _mapper.Map(updateDto, sparePart);
            await _repository.UpdateAsync(sparePart);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task<SparePartResponseDto?> GetByPartCodeAsync(string partCode)
        {
            var sparePart = await _repository.GetByPartCodeAsync(partCode);
            if (sparePart == null) return null;
            
            var dto = _mapper.Map<SparePartResponseDto>(sparePart);
            await EnrichSparePartDto(dto);
            return dto;
        }

        public async Task<IEnumerable<SparePartResponseDto>> GetActiveSparePartsAsync()
        {
            var spareParts = await _repository.GetActiveSparePartsAsync();
            var dtos = _mapper.Map<IEnumerable<SparePartResponseDto>>(spareParts);
            foreach (var dto in dtos)
            {
                await EnrichSparePartDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<SparePartResponseDto>> GetSparePartsByCategoryAsync(Guid categoryId)
        {
            var spareParts = await _repository.GetSparePartsByCategoryAsync(categoryId);
            var dtos = _mapper.Map<IEnumerable<SparePartResponseDto>>(spareParts);
            foreach (var dto in dtos)
            {
                await EnrichSparePartDto(dto);
            }
            return dtos;
        }

        private async Task EnrichSparePartDto(SparePartResponseDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(dto.SpareCategoryId);
            dto.SpareCategoryName = category?.Name ?? "Unknown";
        }
    }
}