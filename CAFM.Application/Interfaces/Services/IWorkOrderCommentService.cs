using CAFM.Application.DTOs.WorkOrderComment;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IWorkOrderCommentService
    {
        Task<WorkOrderCommentResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<WorkOrderCommentResponseDto>> GetByWorkOrderIdAsync(Guid workOrderId);
        Task<WorkOrderCommentResponseDto> CreateAsync(CreateWorkOrderCommentDto createDto);
        Task DeleteAsync(Guid id);
    }
}
