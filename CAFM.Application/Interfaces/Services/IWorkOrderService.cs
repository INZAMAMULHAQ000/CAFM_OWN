using CAFM.Application.DTOs.WorkOrder;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IWorkOrderService
    {
        Task<WorkOrderResponseDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<WorkOrderResponseDto>> GetAllAsync();
        Task<WorkOrderResponseDto> CreateAsync(CreateWorkOrderDto createDto);
        Task UpdateAsync(UpdateWorkOrderDto updateDto);
        Task DeleteAsync(Guid id);

        Task AssignTechnicianAsync(Guid workOrderId, Guid technicianId);
        Task ChangeStatusAsync(Guid workOrderId, Guid statusId);
        Task<IEnumerable<WorkOrderResponseDto>> GetByTechnicianAsync(Guid technicianId);
        Task<IEnumerable<WorkOrderResponseDto>> GetByStatusAsync(Guid statusId);
        Task<IEnumerable<WorkOrderResponseDto>> GetOverdueWorkOrdersAsync();
    }
}
