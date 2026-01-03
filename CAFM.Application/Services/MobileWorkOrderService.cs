using AutoMapper;
using CAFM.Application.DTOs.WorkOrder;
using CAFM.Application.Interfaces.Repositories;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CAFM.Application.DTOs.WorkOrderTask;

namespace CAFM.Application.Services
{
    public class MobileWorkOrderService : IMobileWorkOrderService
    {
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly IWorkOrderTaskRepository _workOrderTaskRepository;
        private readonly IWorkOrderAttachmentRepository _workOrderAttachmentRepository;
        private readonly IStatusRepository _statusRepository;
        private readonly IMapper _mapper;

        public MobileWorkOrderService(
            IWorkOrderRepository workOrderRepository,
            IWorkOrderTaskRepository workOrderTaskRepository,
            IWorkOrderAttachmentRepository workOrderAttachmentRepository,
            IStatusRepository statusRepository,
            IMapper mapper)
        {
            _workOrderRepository = workOrderRepository;
            _workOrderTaskRepository = workOrderTaskRepository;
            _workOrderAttachmentRepository = workOrderAttachmentRepository;
            _statusRepository = statusRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MobileWorkOrderResponseDto>> GetMyWorkOrdersAsync(Guid technicianId)
        {
            var workOrders = await _workOrderRepository
                .GetQueryable()
                .Where(wo => wo.AssignedToUserId == technicianId)
                .OrderByDescending(wo => wo.CreatedDate)
                .ToListAsync();

            var mobileWorkOrders = new List<MobileWorkOrderResponseDto>();

            foreach (var workOrder in workOrders)
            {
                var mobileDto = _mapper.Map<MobileWorkOrderResponseDto>(workOrder);
                
                // Set attachment count
                var attachmentCount = await _workOrderAttachmentRepository
                    .GetQueryable()
                    .CountAsync(att => att.WorkOrderId == workOrder.Id);
                mobileDto.AttachmentCount = attachmentCount;

                // Map tasks to mobile format
                var tasks = await _workOrderTaskRepository
                    .GetQueryable()
                    .Where(t => t.WorkOrderId == workOrder.Id)
                    .ToListAsync();
                
                mobileDto.Tasks = tasks.Select(t => new DTOs.WorkOrderTask.MobileWorkOrderTaskResponseDto
                {
                    Id = t.Id,
                    Description = t.TaskDescription,
                    Status = (int)t.Status,
                    CompletedAt = t.CompletedAt,
                    CompletedBy = t.CompletedBy,
                    AttachmentCount = 0 // We could also count attachments per task if needed
                }).ToList();

                mobileWorkOrders.Add(mobileDto);
            }

            return mobileWorkOrders;
        }

        public async Task<MobileWorkOrderResponseDto?> GetByIdAsync(Guid id, Guid technicianId)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(id);
            
            if (workOrder == null || workOrder.AssignedToUserId != technicianId)
            {
                return null;
            }

            var mobileDto = _mapper.Map<MobileWorkOrderResponseDto>(workOrder);
            
            // Set attachment count
            var attachmentCount = await _workOrderAttachmentRepository
                .GetQueryable()
                .CountAsync(att => att.WorkOrderId == workOrder.Id);
            mobileDto.AttachmentCount = attachmentCount;

            // Map tasks to mobile format
            var tasks = await _workOrderTaskRepository
                .GetQueryable()
                .Where(t => t.WorkOrderId == workOrder.Id)
                .ToListAsync();
            
            mobileDto.Tasks = tasks.Select(t => new DTOs.WorkOrderTask.MobileWorkOrderTaskResponseDto
            {
                Id = t.Id,
                Description = t.TaskDescription,
                Status = (int)t.Status,
                CompletedAt = t.CompletedAt,
                CompletedBy = t.CompletedBy,
                AttachmentCount = 0
            }).ToList();

            return mobileDto;
        }

        public async Task<MobileWorkOrderResponseDto?> StartWorkOrderAsync(Guid id, Guid technicianId, StartWorkOrderRequestDto request)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(id);
            
            if (workOrder == null || workOrder.AssignedToUserId != technicianId)
            {
                return null;
            }

            // Update work order with start information
            workOrder.TechnicianRemarks = request.TechnicianRemarks;
            workOrder.StartedAt = request.StartedAt;
            workOrder.UpdatedAt = DateTime.UtcNow;

            await _workOrderRepository.UpdateAsync(workOrder);

            var mobileDto = _mapper.Map<MobileWorkOrderResponseDto>(workOrder);
            
            // Set attachment count
            var attachmentCount = await _workOrderAttachmentRepository
                .GetQueryable()
                .CountAsync(att => att.WorkOrderId == workOrder.Id);
            mobileDto.AttachmentCount = attachmentCount;

            // Map tasks to mobile format
            var tasks = await _workOrderTaskRepository
                .GetQueryable()
                .Where(t => t.WorkOrderId == workOrder.Id)
                .ToListAsync();
            
            mobileDto.Tasks = tasks.Select(t => new DTOs.WorkOrderTask.MobileWorkOrderTaskResponseDto
            {
                Id = t.Id,
                Description = t.TaskDescription,
                Status = (int)t.Status,
                CompletedAt = t.CompletedAt,
                CompletedBy = t.CompletedBy,
                AttachmentCount = 0
            }).ToList();

            return mobileDto;
        }

        public async Task<MobileWorkOrderResponseDto?> CompleteWorkOrderAsync(Guid id, Guid technicianId, CompleteWorkOrderRequestDto request)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(id);
            
            if (workOrder == null || workOrder.AssignedToUserId != technicianId)
            {
                return null;
            }

            // Update work order with completion information
            workOrder.TechnicianRemarks = request.TechnicianRemarks;
            workOrder.TimeSpent = request.TimeSpent;
            workOrder.ClosedDate = request.CompletedAt;
            workOrder.UpdatedAt = DateTime.UtcNow;

            // Find and set the completed status
            var completedStatus = await _statusRepository.GetQueryable()
                .Where(s => s.Name.ToLower() == "completed" || s.Name.ToLower() == "closed" || s.IsClosedState)
                .FirstOrDefaultAsync();
            
            if (completedStatus != null)
            {
                workOrder.StatusId = completedStatus.Id;
            }

            await _workOrderRepository.UpdateAsync(workOrder);

            var mobileDto = _mapper.Map<MobileWorkOrderResponseDto>(workOrder);
            
            // Set attachment count
            var attachmentCount = await _workOrderAttachmentRepository
                .GetQueryable()
                .CountAsync(att => att.WorkOrderId == workOrder.Id);
            mobileDto.AttachmentCount = attachmentCount;

            // Map tasks to mobile format
            var tasks = await _workOrderTaskRepository
                .GetQueryable()
                .Where(t => t.WorkOrderId == workOrder.Id)
                .ToListAsync();
            
            mobileDto.Tasks = tasks.Select(t => new DTOs.WorkOrderTask.MobileWorkOrderTaskResponseDto
            {
                Id = t.Id,
                Description = t.TaskDescription,
                Status = (int)t.Status,
                CompletedAt = t.CompletedAt,
                CompletedBy = t.CompletedBy,
                AttachmentCount = 0
            }).ToList();

            return mobileDto;
        }

        public async Task<MobileWorkOrderResponseDto?> UpdateWorkOrderAsync(Guid id, Guid technicianId, MobileUpdateWorkOrderDto request)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(id);
            
            if (workOrder == null || workOrder.AssignedToUserId != technicianId)
            {
                return null;
            }

            // Update allowed fields
            if (!string.IsNullOrEmpty(request.TechnicianRemarks))
            {
                workOrder.TechnicianRemarks = request.TechnicianRemarks;
            }

            if (request.TimeSpent.HasValue)
            {
                workOrder.TimeSpent = request.TimeSpent;
            }

            if (request.StartedAt.HasValue)
            {
                workOrder.StartedAt = request.StartedAt;
            }

            if (request.PausedAt.HasValue)
            {
                workOrder.PausedAt = request.PausedAt;
            }

            workOrder.IsPaused = request.IsPaused;

            if (request.StatusId.HasValue)
            {
                workOrder.StatusId = request.StatusId.Value;
            }

            workOrder.UpdatedAt = DateTime.UtcNow;

            await _workOrderRepository.UpdateAsync(workOrder);

            var mobileDto = _mapper.Map<MobileWorkOrderResponseDto>(workOrder);
            
            // Set attachment count
            var attachmentCount = await _workOrderAttachmentRepository
                .GetQueryable()
                .CountAsync(att => att.WorkOrderId == workOrder.Id);
            mobileDto.AttachmentCount = attachmentCount;

            // Map tasks to mobile format
            var tasks = await _workOrderTaskRepository
                .GetQueryable()
                .Where(t => t.WorkOrderId == workOrder.Id)
                .ToListAsync();
            
            mobileDto.Tasks = tasks.Select(t => new DTOs.WorkOrderTask.MobileWorkOrderTaskResponseDto
            {
                Id = t.Id,
                Description = t.TaskDescription,
                Status = (int)t.Status,
                CompletedAt = t.CompletedAt,
                CompletedBy = t.CompletedBy,
                AttachmentCount = 0
            }).ToList();

            return mobileDto;
        }

        public async Task<WorkOrderSyncResponseDto> SyncWorkOrdersAsync(Guid technicianId, WorkOrderSyncRequestDto request)
        {
            var query = _workOrderRepository
                .GetQueryable()
                .Where(wo => wo.AssignedToUserId == technicianId);

            if (request.LastSyncAt.HasValue)
            {
                query = query.Where(wo => wo.UpdatedAt > request.LastSyncAt.Value || wo.CreatedDate > request.LastSyncAt.Value);
            }

            var totalCount = await query.CountAsync();
            var workOrders = await query
                .OrderByDescending(wo => wo.UpdatedAt)
                .ThenByDescending(wo => wo.CreatedDate)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            var mobileWorkOrders = new List<MobileWorkOrderResponseDto>();

            foreach (var workOrder in workOrders)
            {
                var mobileDto = _mapper.Map<MobileWorkOrderResponseDto>(workOrder);
                
                // Set attachment count
                var attachmentCount = await _workOrderAttachmentRepository
                    .GetQueryable()
                    .CountAsync(att => att.WorkOrderId == workOrder.Id);
                mobileDto.AttachmentCount = attachmentCount;

                // Map tasks to mobile format
                var tasks = await _workOrderTaskRepository
                    .GetQueryable()
                    .Where(t => t.WorkOrderId == workOrder.Id)
                    .ToListAsync();
                
                mobileDto.Tasks = tasks.Select(t => new DTOs.WorkOrderTask.MobileWorkOrderTaskResponseDto
                {
                    Id = t.Id,
                    Description = t.TaskDescription,
                    Status = (int)t.Status,
                    CompletedAt = t.CompletedAt,
                    CompletedBy = t.CompletedBy,
                    AttachmentCount = 0
                }).ToList();

                mobileWorkOrders.Add(mobileDto);
            }

            return new WorkOrderSyncResponseDto
            {
                WorkOrders = mobileWorkOrders,
                LastSyncAt = DateTime.UtcNow,
                HasMore = totalCount > request.Page * request.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<bool> CanAccessWorkOrderAsync(Guid workOrderId, Guid technicianId)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(workOrderId);
            return workOrder != null && workOrder.AssignedToUserId == technicianId;
        }


    }
}