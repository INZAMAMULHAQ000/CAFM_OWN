using CAFM.Application.DTOs.WorkOrderAttachment;
using CAFM.Application.Interfaces.Repositories;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Application.Services
{
    public class MobileAttachmentService : IMobileAttachmentService
    {
        private readonly IWorkOrderAttachmentRepository _attachmentRepository;
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly IMobileWorkOrderService _mobileWorkOrderService;

        public MobileAttachmentService(
            IWorkOrderAttachmentRepository attachmentRepository,
            IWorkOrderRepository workOrderRepository,
            IMobileWorkOrderService mobileWorkOrderService)
        {
            _attachmentRepository = attachmentRepository;
            _workOrderRepository = workOrderRepository;
            _mobileWorkOrderService = mobileWorkOrderService;
        }

        public async Task<bool> UploadWorkOrderAttachmentAsync(UploadWorkOrderAttachmentRequestDto request, Guid technicianId)
        {
            // Check if the technician can access the work order
            var canAccess = await _mobileWorkOrderService.CanAccessWorkOrderAsync(request.WorkOrderId, technicianId);
            if (!canAccess)
            {
                return false;
            }

            // Create new attachment
            var attachment = new WorkOrderAttachment
            {
                Id = Guid.NewGuid(),
                WorkOrderId = request.WorkOrderId,
                FileName = request.FileName,
                FileUrl = request.FileUrl
            };

            await _attachmentRepository.AddAsync(attachment);
            return true;
        }

        public async Task<bool> CanAccessWorkOrderForAttachmentAsync(Guid workOrderId, Guid technicianId)
        {
            return await _mobileWorkOrderService.CanAccessWorkOrderAsync(workOrderId, technicianId);
        }
    }
}