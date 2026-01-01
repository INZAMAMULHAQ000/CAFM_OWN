using AutoMapper;
using CAFM.Application.DTOs.Complaint;
using CAFM.Application.DTOs.WorkOrder;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class ComplaintService : IComplaintService
    {
        private readonly IComplaintRepository _repository;
        private readonly IWorkOrderService _workOrderService;
        private readonly IStatusRepository _statusRepository;
        private readonly IMapper _mapper;

        public ComplaintService(
            IComplaintRepository repository,
            IWorkOrderService workOrderService,
            IStatusRepository statusRepository,
            IMapper mapper)
        {
            _repository = repository;
            _workOrderService = workOrderService;
            _statusRepository = statusRepository;
            _mapper = mapper;
        }

        public async Task<ComplaintResponseDto> CreateComplaintAsync(CreateComplaintDto createComplaintDto)
        {
            var complaint = _mapper.Map<Complaint>(createComplaintDto);
            
            // Set default status (Open)
            var statuses = await _statusRepository.FindAsync(s => s.Name == "Open");
            var openStatus = statuses.FirstOrDefault();
            if (openStatus == null) throw new InvalidOperationException("Default 'Open' status not found");
            
            complaint.StatusId = openStatus.Id;
            complaint.ComplaintNumber = await GenerateComplaintNumberAsync();
            
            await _repository.AddAsync(complaint);
            return _mapper.Map<ComplaintResponseDto>(complaint);
        }

        public async Task UpdateComplaintAsync(UpdateComplaintDto updateComplaintDto)
        {
            var complaint = await _repository.GetByIdAsync(updateComplaintDto.Id);
            if (complaint == null) throw new KeyNotFoundException("Complaint not found");
            
            _mapper.Map(updateComplaintDto, complaint);
            await _repository.UpdateAsync(complaint);
        }

        public async Task<ComplaintResponseDto?> GetComplaintByIdAsync(Guid id)
        {
            var complaint = await _repository.GetComplaintWithDetailsAsync(id);
            return _mapper.Map<ComplaintResponseDto>(complaint);
        }

        public async Task<IEnumerable<ComplaintResponseDto>> GetAllComplaintsAsync()
        {
            var complaints = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ComplaintResponseDto>>(complaints);
        }

        public async Task DeleteComplaintAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task<Guid> CreateWorkOrderFromComplaintAsync(Guid complaintId, Guid createdByUserId)
        {
            var complaint = await _repository.GetComplaintWithDetailsAsync(complaintId);
            if (complaint == null) throw new KeyNotFoundException("Complaint not found");
            
            if (complaint.WorkOrderId.HasValue) 
                throw new InvalidOperationException($"Complaint already has a Work Order: {complaint.WorkOrder?.WorkOrderNumber}");

            // Create Work Order
            var createWoDto = new CreateWorkOrderDto
            {
                AssetId = complaint.AssetId,
                LocationId = complaint.LocationId,
                WorkOrderType = WorkOrderType.Breakdown,
                PriorityId = complaint.PriorityId,
                CreatedByUserId = createdByUserId,
                Description = $"From Complaint {complaint.ComplaintNumber}: {complaint.Description}",
                InitialTasks = new List<CAFM.Application.DTOs.WorkOrderTask.CreateWorkOrderTaskDto>() 
            };
            
            var woResponse = await _workOrderService.CreateAsync(createWoDto);
            
            // Link back
            complaint.WorkOrderId = woResponse.Id;
            
            // Sync Status
            complaint.StatusId = woResponse.StatusId;
            
            await _repository.UpdateAsync(complaint);
            
            return woResponse.Id;
        }

        public async Task<IEnumerable<ComplaintResponseDto>> GetComplaintsByLocationAsync(Guid locationId)
        {
            var complaints = await _repository.GetComplaintsByLocationAsync(locationId);
            return _mapper.Map<IEnumerable<ComplaintResponseDto>>(complaints);
        }

        public async Task<IEnumerable<ComplaintResponseDto>> GetComplaintsByStatusAsync(Guid statusId)
        {
            var complaints = await _repository.GetComplaintsByStatusAsync(statusId);
            return _mapper.Map<IEnumerable<ComplaintResponseDto>>(complaints);
        }

        public async Task<IEnumerable<ComplaintResponseDto>> GetComplaintsWithoutWorkOrderAsync()
        {
            var complaints = await _repository.FindAsync(c => c.WorkOrderId == null);
            return _mapper.Map<IEnumerable<ComplaintResponseDto>>(complaints);
        }

        public async Task<IEnumerable<ComplaintResponseDto>> GetComplaintsWithWorkOrderAsync()
        {
            var complaints = await _repository.FindAsync(c => c.WorkOrderId != null);
            return _mapper.Map<IEnumerable<ComplaintResponseDto>>(complaints);
        }

        private async Task<string> GenerateComplaintNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var prefix = $"CMP-{year}-";
            var lastNumber = await _repository.GetLastComplaintNumberAsync();
            
            int nextSequence = 1;
            if (!string.IsNullOrEmpty(lastNumber))
            {
                var parts = lastNumber.Split('-');
                if (parts.Length == 3 && parts[1] == year.ToString() && int.TryParse(parts[2], out int lastSequence))
                {
                    nextSequence = lastSequence + 1;
                }
            }
            
            return $"{prefix}{nextSequence:D5}";
        }
    }
}
