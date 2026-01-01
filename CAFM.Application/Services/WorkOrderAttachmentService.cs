using AutoMapper;
using CAFM.Application.DTOs.WorkOrderAttachment;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class WorkOrderAttachmentService : IWorkOrderAttachmentService
    {
        private readonly IWorkOrderAttachmentRepository _repository;
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly IMapper _mapper;

        public WorkOrderAttachmentService(IWorkOrderAttachmentRepository repository, IWorkOrderRepository workOrderRepository, IMapper mapper)
        {
            _repository = repository;
            _workOrderRepository = workOrderRepository;
            _mapper = mapper;
        }

        public async Task<WorkOrderAttachmentResponseDto?> GetByIdAsync(Guid id)
        {
            var attachment = await _repository.GetByIdAsync(id);
            return _mapper.Map<WorkOrderAttachmentResponseDto>(attachment);
        }

        public async Task<IEnumerable<WorkOrderAttachmentResponseDto>> GetByWorkOrderIdAsync(Guid workOrderId)
        {
            var attachments = await _repository.FindAsync(a => a.WorkOrderId == workOrderId);
            return _mapper.Map<IEnumerable<WorkOrderAttachmentResponseDto>>(attachments);
        }

        public async Task<WorkOrderAttachmentResponseDto> CreateAsync(CreateWorkOrderAttachmentDto createDto)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(createDto.WorkOrderId);
            if (workOrder == null) throw new KeyNotFoundException("WorkOrder not found");

            var attachment = _mapper.Map<WorkOrderAttachment>(createDto);
            var createdAttachment = await _repository.AddAsync(attachment);
            return _mapper.Map<WorkOrderAttachmentResponseDto>(createdAttachment);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }
    }
}
