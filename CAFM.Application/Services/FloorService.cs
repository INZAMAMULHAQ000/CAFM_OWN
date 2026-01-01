using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.Floor;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class FloorService : IFloorService
    {
        private readonly IRepository<Floor> _repository;
        private readonly IMapper _mapper;

        public FloorService(IRepository<Floor> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FloorResponseDto>> GetAllAsync()
        {
            var floors = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<FloorResponseDto>>(floors);
        }

        public async Task<FloorResponseDto?> GetByIdAsync(Guid id)
        {
            var floor = await _repository.GetByIdAsync(id);
            return _mapper.Map<FloorResponseDto>(floor);
        }

        public async Task<FloorResponseDto> CreateAsync(CreateFloorDto createDto)
        {
            var floor = _mapper.Map<Floor>(createDto);
            var createdFloor = await _repository.AddAsync(floor);
            return _mapper.Map<FloorResponseDto>(createdFloor);
        }

        public async Task UpdateAsync(UpdateFloorDto updateDto)
        {
            var floor = await _repository.GetByIdAsync(updateDto.Id);
            if (floor == null) throw new KeyNotFoundException("Floor not found");

            _mapper.Map(updateDto, floor);
            await _repository.UpdateAsync(floor);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
