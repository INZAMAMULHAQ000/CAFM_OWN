using AutoMapper;
using CAFM.Application.DTOs.WorkOrderComment;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class WorkOrderCommentService : IWorkOrderCommentService
    {
        private readonly IWorkOrderCommentRepository _repository;
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly IMapper _mapper;

        public WorkOrderCommentService(IWorkOrderCommentRepository repository, IWorkOrderRepository workOrderRepository, IMapper mapper)
        {
            _repository = repository;
            _workOrderRepository = workOrderRepository;
            _mapper = mapper;
        }

        public async Task<WorkOrderCommentResponseDto?> GetByIdAsync(Guid id)
        {
            var comment = await _repository.GetByIdAsync(id);
            return _mapper.Map<WorkOrderCommentResponseDto>(comment);
        }

        public async Task<IEnumerable<WorkOrderCommentResponseDto>> GetByWorkOrderIdAsync(Guid workOrderId)
        {
            var comments = await _repository.FindAsync(c => c.WorkOrderId == workOrderId);
            return _mapper.Map<IEnumerable<WorkOrderCommentResponseDto>>(comments);
        }

        public async Task<WorkOrderCommentResponseDto> CreateAsync(CreateWorkOrderCommentDto createDto)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(createDto.WorkOrderId);
            if (workOrder == null) throw new KeyNotFoundException("WorkOrder not found");

            var comment = _mapper.Map<WorkOrderComment>(createDto);
            var createdComment = await _repository.AddAsync(comment);
            return _mapper.Map<WorkOrderCommentResponseDto>(createdComment);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
