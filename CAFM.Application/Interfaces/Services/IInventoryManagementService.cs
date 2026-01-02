using CAFM.Application.DTOs.WorkOrderSpare;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IInventoryManagementService
    {
        // Issue spare parts to a work order
        Task<WorkOrderSpareResponseDto> IssueSpareToWorkOrderAsync(Guid workOrderId, Guid sparePartId, int quantity, string? remarks = null);
        
        // Return spare parts from a work order
        Task<WorkOrderSpareResponseDto> ReturnSpareFromWorkOrderAsync(Guid workOrderId, Guid sparePartId, int quantity, string? remarks = null);
        
        // Get spare consumption by work order
        Task<IEnumerable<WorkOrderSpareResponseDto>> GetSpareConsumptionByWorkOrderAsync(Guid workOrderId);
        
        // Get spare consumption by spare part
        Task<IEnumerable<WorkOrderSpareResponseDto>> GetSpareConsumptionBySparePartAsync(Guid sparePartId);
    }
}