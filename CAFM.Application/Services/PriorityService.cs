using AutoMapper;
using CAFM.Application.DTOs.Priority;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class PriorityService : IPriorityService
    {
        private readonly IPriorityRepository _repository;
        private readonly IMapper _mapper;

        public PriorityService(IPriorityRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PriorityResponseDto>> GetAllAsync()
        {
            var priorities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<PriorityResponseDto>>(priorities);
        }

        public async Task<PriorityResponseDto?> GetByIdAsync(Guid id)
        {
            var priority = await _repository.GetByIdAsync(id);
            return _mapper.Map<PriorityResponseDto>(priority);
        }

        public async Task<PriorityResponseDto> CreateAsync(CreatePriorityDto createDto)
        {
            var priority = _mapper.Map<Priority>(createDto);
            var createdPriority = await _repository.AddAsync(priority);
            return _mapper.Map<PriorityResponseDto>(createdPriority);
        }

        public async Task UpdateAsync(UpdatePriorityDto updateDto)
        {
            var priority = await _repository.GetByIdAsync(updateDto.Id);
            if (priority == null) throw new KeyNotFoundException("Priority not found");

            _mapper.Map(updateDto, priority);
            await _repository.UpdateAsync(priority);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
