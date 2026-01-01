using AutoMapper;
using CAFM.Application.DTOs.WorkOrderTask;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class WorkOrderTaskService : IWorkOrderTaskService
    {
        private readonly IWorkOrderTaskRepository _repository;
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly IMapper _mapper;

        public WorkOrderTaskService(IWorkOrderTaskRepository repository, IWorkOrderRepository workOrderRepository, IMapper mapper)
        {
            _repository = repository;
            _workOrderRepository = workOrderRepository;
            _mapper = mapper;
        }

        public async Task<WorkOrderTaskResponseDto?> GetByIdAsync(Guid id)
        {
            var task = await _repository.GetByIdAsync(id);
            return _mapper.Map<WorkOrderTaskResponseDto>(task);
        }

        public async Task<IEnumerable<WorkOrderTaskResponseDto>> GetByWorkOrderIdAsync(Guid workOrderId)
        {
            var tasks = await _repository.FindAsync(t => t.WorkOrderId == workOrderId);
            return _mapper.Map<IEnumerable<WorkOrderTaskResponseDto>>(tasks);
        }

        public async Task<WorkOrderTaskResponseDto> CreateAsync(CreateWorkOrderTaskDto createDto)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(createDto.WorkOrderId);
            if (workOrder == null) throw new KeyNotFoundException("WorkOrder not found");

            var task = _mapper.Map<WorkOrderTask>(createDto);
            var createdTask = await _repository.AddAsync(task);
            return _mapper.Map<WorkOrderTaskResponseDto>(createdTask);
        }

        public async Task UpdateAsync(UpdateWorkOrderTaskDto updateDto)
        {
            var task = await _repository.GetByIdAsync(updateDto.Id);
            if (task == null) throw new KeyNotFoundException("WorkOrderTask not found");

            _mapper.Map(updateDto, task);
            
            if (updateDto.IsCompleted && !task.IsCompleted)
            {
                task.CompletedAt = DateTime.UtcNow;
            }
            else if (!updateDto.IsCompleted)
            {
                task.CompletedAt = null;
            }

            await _repository.UpdateAsync(task);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
