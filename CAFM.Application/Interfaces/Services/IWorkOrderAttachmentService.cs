using CAFM.Application.DTOs.WorkOrderAttachment;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IWorkOrderAttachmentService
    {
        Task<WorkOrderAttachmentResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<WorkOrderAttachmentResponseDto>> GetByWorkOrderIdAsync(Guid workOrderId);
        Task<WorkOrderAttachmentResponseDto> CreateAsync(CreateWorkOrderAttachmentDto createDto);
        Task DeleteAsync(Guid id);
    }
}
