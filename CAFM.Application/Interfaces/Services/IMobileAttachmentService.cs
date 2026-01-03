using CAFM.Application.DTOs.WorkOrderAttachment;
using System;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IMobileAttachmentService
    {
        Task<bool> UploadWorkOrderAttachmentAsync(UploadWorkOrderAttachmentRequestDto request, Guid technicianId);
        Task<bool> CanAccessWorkOrderForAttachmentAsync(Guid workOrderId, Guid technicianId);
    }
}