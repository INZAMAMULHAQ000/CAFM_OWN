using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using CAFM.Application.DTOs.Location;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class LocationService : ILocationService
    {
        private readonly IRepository<Location> _repository;
        private readonly IMapper _mapper;

        public LocationService(IRepository<Location> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LocationResponseDto>> GetAllAsync()
        {
            var locations = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<LocationResponseDto>>(locations);
        }

        public async Task<LocationResponseDto?> GetByIdAsync(Guid id)
        {
            var location = await _repository.GetByIdAsync(id);
            return _mapper.Map<LocationResponseDto>(location);
        }

        public async Task<LocationResponseDto> CreateAsync(CreateLocationDto createDto)
        {
            var location = _mapper.Map<Location>(createDto);
            var createdLocation = await _repository.AddAsync(location);
            return _mapper.Map<LocationResponseDto>(createdLocation);
        }

        public async Task UpdateAsync(UpdateLocationDto updateDto)
        {
            var location = await _repository.GetByIdAsync(updateDto.Id);
            if (location == null) throw new KeyNotFoundException("Location not found");

            _mapper.Map(updateDto, location);
            await _repository.UpdateAsync(location);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
