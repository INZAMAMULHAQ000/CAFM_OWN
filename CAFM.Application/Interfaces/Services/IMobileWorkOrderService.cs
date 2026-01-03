using CAFM.Application.DTOs.WorkOrder;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IMobileWorkOrderService
    {
        Task<IEnumerable<MobileWorkOrderResponseDto>> GetMyWorkOrdersAsync(Guid technicianId);
        Task<MobileWorkOrderResponseDto?> GetByIdAsync(Guid id, Guid technicianId);
        Task<MobileWorkOrderResponseDto?> StartWorkOrderAsync(Guid id, Guid technicianId, StartWorkOrderRequestDto request);
        Task<MobileWorkOrderResponseDto?> CompleteWorkOrderAsync(Guid id, Guid technicianId, CompleteWorkOrderRequestDto request);
        Task<MobileWorkOrderResponseDto?> UpdateWorkOrderAsync(Guid id, Guid technicianId, MobileUpdateWorkOrderDto request);
        Task<WorkOrderSyncResponseDto> SyncWorkOrdersAsync(Guid technicianId, WorkOrderSyncRequestDto request);
        Task<bool> CanAccessWorkOrderAsync(Guid workOrderId, Guid technicianId);
    }
}