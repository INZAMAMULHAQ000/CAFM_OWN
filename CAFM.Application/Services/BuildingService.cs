using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.Building;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class BuildingService : IBuildingService
    {
        private readonly IRepository<Building> _repository;
        private readonly IMapper _mapper;

        public BuildingService(IRepository<Building> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BuildingResponseDto>> GetAllAsync()
        {
            var buildings = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<BuildingResponseDto>>(buildings);
        }

        public async Task<BuildingResponseDto?> GetByIdAsync(Guid id)
        {
            var building = await _repository.GetByIdAsync(id);
            return _mapper.Map<BuildingResponseDto>(building);
        }

        public async Task<BuildingResponseDto> CreateAsync(CreateBuildingDto createDto)
        {
            var building = _mapper.Map<Building>(createDto);
            var createdBuilding = await _repository.AddAsync(building);
            return _mapper.Map<BuildingResponseDto>(createdBuilding);
        }

        public async Task UpdateAsync(UpdateBuildingDto updateDto)
        {
            var building = await _repository.GetByIdAsync(updateDto.Id);
            if (building == null) throw new KeyNotFoundException("Building not found");

            _mapper.Map(updateDto, building);
            await _repository.UpdateAsync(building);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
