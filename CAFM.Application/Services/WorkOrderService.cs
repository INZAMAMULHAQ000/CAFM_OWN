using AutoMapper;
using CAFM.Application.DTOs.WorkOrder;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System.Text.RegularExpressions;

namespace CAFM.Application.Services
{
    public class WorkOrderService : IWorkOrderService
    {
        private readonly IWorkOrderRepository _repository;
        private readonly IPriorityRepository _priorityRepository;
        private readonly IStatusRepository _statusRepository;
        private readonly IWorkOrderTaskRepository _taskRepository;
        private readonly IComplaintRepository _complaintRepository;
        private readonly IContractAssetService _contractAssetService;
        private readonly IMapper _mapper;

        public WorkOrderService(
            IWorkOrderRepository repository,
            IPriorityRepository priorityRepository,
            IStatusRepository statusRepository,
            IWorkOrderTaskRepository taskRepository,
            IComplaintRepository complaintRepository,
            IContractAssetService contractAssetService,
            IMapper mapper)
        {
            _repository = repository;
            _priorityRepository = priorityRepository;
            _statusRepository = statusRepository;
            _taskRepository = taskRepository;
            _complaintRepository = complaintRepository;
            _contractAssetService = contractAssetService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<WorkOrderResponseDto>> GetAllAsync()
        {
            var workOrders = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<WorkOrderResponseDto>>(workOrders);
        }

        public async Task<WorkOrderResponseDto?> GetByIdAsync(Guid id)
        {
            var workOrder = await _repository.GetWorkOrderWithDetailsAsync(id);
            return _mapper.Map<WorkOrderResponseDto>(workOrder);
        }

        public async Task<WorkOrderResponseDto> CreateAsync(CreateWorkOrderDto createDto)
        {
            var priority = await _priorityRepository.GetByIdAsync(createDto.PriorityId);
            if (priority == null) throw new KeyNotFoundException("Priority not found");

            // Assuming initial status is "Open" or similar. For now, we need to find a default status or pass it in DTO.
            // Let's assume we fetch the "Open" status or similar. 
            // Better yet, let's find the first non-closed status if not specified, or just "Open".
            // Since we don't have hardcoded IDs, we might search by name or a flag.
            // For this implementation, I'll assume we query for "Open" status.
            var statuses = await _statusRepository.FindAsync(s => s.Name == "Open");
            var initialStatus = statuses.FirstOrDefault();
            if (initialStatus == null) throw new InvalidOperationException("Default 'Open' status not found in database.");

            var workOrder = _mapper.Map<WorkOrder>(createDto);
            workOrder.StatusId = initialStatus.Id;
            workOrder.WorkOrderNumber = await GenerateWorkOrderNumberAsync();
            
            // SLA Calculation
            workOrder.SLAStartTime = DateTime.UtcNow;
            workOrder.SLAEndTime = workOrder.SLAStartTime.Value.AddMinutes(priority.ResolutionTimeMinutes);

            // Auto-assign vendor if the work order is for an asset under an active AMC contract
            if (createDto.AssetId.HasValue)
            {
                var vendorId = await _contractAssetService.GetActiveVendorIdForAssetAsync(createDto.AssetId.Value);
                if (vendorId.HasValue)
                {
                    workOrder.VendorId = vendorId.Value;
                }
            }

            if (createDto.InitialTasks != null && createDto.InitialTasks.Any())
            {
                foreach (var taskDto in createDto.InitialTasks)
                {
                    workOrder.Tasks.Add(new WorkOrderTask
                    {
                        TaskDescription = taskDto.TaskDescription,
                        IsCompleted = false
                    });
                }
            }

            var createdWorkOrder = await _repository.AddAsync(workOrder);
            return _mapper.Map<WorkOrderResponseDto>(createdWorkOrder);
        }

        public async Task UpdateAsync(UpdateWorkOrderDto updateDto)
        {
            var workOrder = await _repository.GetByIdAsync(updateDto.Id);
            if (workOrder == null) throw new KeyNotFoundException("WorkOrder not found");

            _mapper.Map(updateDto, workOrder);
            await _repository.UpdateAsync(workOrder);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task AssignTechnicianAsync(Guid workOrderId, Guid technicianId)
        {
            var workOrder = await _repository.GetByIdAsync(workOrderId);
            if (workOrder == null) throw new KeyNotFoundException("WorkOrder not found");

            workOrder.AssignedToUserId = technicianId;
            
            // Update status to "Assigned" if current status is "Open"
            // This is a simple state transition logic.
            var currentStatus = await _statusRepository.GetByIdAsync(workOrder.StatusId);
            if (currentStatus != null && currentStatus.Name == "Open")
            {
                var assignedStatus = (await _statusRepository.FindAsync(s => s.Name == "Assigned")).FirstOrDefault();
                if (assignedStatus != null)
                {
                    workOrder.StatusId = assignedStatus.Id;
                }
            }

            await _repository.UpdateAsync(workOrder);

            // Sync Complaint status if linked
            var linkedComplaint = (await _complaintRepository.FindAsync(c => c.WorkOrderId == workOrder.Id)).FirstOrDefault();
            if (linkedComplaint != null)
            {
                linkedComplaint.StatusId = workOrder.StatusId;
                await _complaintRepository.UpdateAsync(linkedComplaint);
            }
        }

        public async Task ChangeStatusAsync(Guid workOrderId, Guid statusId)
        {
            var workOrder = await _repository.GetWorkOrderWithDetailsAsync(workOrderId);
            if (workOrder == null) throw new KeyNotFoundException("WorkOrder not found");

            var newStatus = await _statusRepository.GetByIdAsync(statusId);
            if (newStatus == null) throw new KeyNotFoundException("Status not found");

            // Status flow validation: cannot close unless tasks completed
            if (newStatus.IsClosedState)
            {
                if (workOrder.Tasks.Any(t => !t.IsCompleted))
                {
                    throw new InvalidOperationException("Cannot close Work Order. All tasks must be completed.");
                }
                workOrder.ClosedDate = DateTime.UtcNow;
            }
            else
            {
                workOrder.ClosedDate = null;
            }

            workOrder.StatusId = statusId;
            await _repository.UpdateAsync(workOrder);

            // Sync Complaint status and closed state if linked
            var linkedComplaint = (await _complaintRepository.FindAsync(c => c.WorkOrderId == workOrder.Id)).FirstOrDefault();
            if (linkedComplaint != null)
            {
                linkedComplaint.StatusId = statusId;
                linkedComplaint.ClosedAt = newStatus.IsClosedState ? DateTime.UtcNow : null;
                await _complaintRepository.UpdateAsync(linkedComplaint);
            }
        }

        public async Task<IEnumerable<WorkOrderResponseDto>> GetByTechnicianAsync(Guid technicianId)
        {
            var workOrders = await _repository.FindAsync(w => w.AssignedToUserId == technicianId);
            return _mapper.Map<IEnumerable<WorkOrderResponseDto>>(workOrders);
        }

        public async Task<IEnumerable<WorkOrderResponseDto>> GetByStatusAsync(Guid statusId)
        {
            var workOrders = await _repository.FindAsync(w => w.StatusId == statusId);
            return _mapper.Map<IEnumerable<WorkOrderResponseDto>>(workOrders);
        }

        public async Task<IEnumerable<WorkOrderResponseDto>> GetOverdueWorkOrdersAsync()
        {
            var overdueWorkOrders = await _repository.GetOverdueWorkOrdersAsync();
            return _mapper.Map<IEnumerable<WorkOrderResponseDto>>(overdueWorkOrders);
        }

        private async Task<string> GenerateWorkOrderNumberAsync()
        {
            // Format: WO-YYYY-00001
            var year = DateTime.UtcNow.Year;
            var prefix = $"WO-{year}-";
            
            var lastWorkOrderNumber = await _repository.GetLastWorkOrderNumberAsync();
            
            int nextSequence = 1;
            if (!string.IsNullOrEmpty(lastWorkOrderNumber))
            {
                // Extract sequence
                // WO-2024-00001
                var parts = lastWorkOrderNumber.Split('-');
                if (parts.Length == 3 && parts[1] == year.ToString() && int.TryParse(parts[2], out int lastSequence))
                {
                    nextSequence = lastSequence + 1;
                }
            }
            
            return $"{prefix}{nextSequence:D5}";
        }
    }
}
