using CAFM.Application.DTOs.WorkOrderTask;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IWorkOrderTaskService
    {
        Task<WorkOrderTaskResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<WorkOrderTaskResponseDto>> GetByWorkOrderIdAsync(Guid workOrderId);
        Task<WorkOrderTaskResponseDto> CreateAsync(CreateWorkOrderTaskDto createDto);
        Task UpdateAsync(UpdateWorkOrderTaskDto updateDto);
        Task DeleteAsync(Guid id);
    }
}
