using AutoMapper;
using CAFM.Application.DTOs.Status;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class StatusService : IStatusService
    {
        private readonly IStatusRepository _repository;
        private readonly IMapper _mapper;

        public StatusService(IStatusRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StatusResponseDto>> GetAllAsync()
        {
            var statuses = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<StatusResponseDto>>(statuses);
        }

        public async Task<StatusResponseDto?> GetByIdAsync(Guid id)
        {
            var status = await _repository.GetByIdAsync(id);
            return _mapper.Map<StatusResponseDto>(status);
        }

        public async Task<StatusResponseDto> CreateAsync(CreateStatusDto createDto)
        {
            var status = _mapper.Map<Status>(createDto);
            var createdStatus = await _repository.AddAsync(status);
            return _mapper.Map<StatusResponseDto>(createdStatus);
        }

        public async Task UpdateAsync(UpdateStatusDto updateDto)
        {
            var status = await _repository.GetByIdAsync(updateDto.Id);
            if (status == null) throw new KeyNotFoundException("Status not found");

            _mapper.Map(updateDto, status);
            await _repository.UpdateAsync(status);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
