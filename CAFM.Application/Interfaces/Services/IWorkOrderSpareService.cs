using CAFM.Application.DTOs.WorkOrderSpare;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IWorkOrderSpareService
    {
        Task<IEnumerable<WorkOrderSpareResponseDto>> GetAllAsync();
        Task<WorkOrderSpareResponseDto?> GetByIdAsync(Guid id);
        Task<WorkOrderSpareResponseDto> CreateAsync(CreateWorkOrderSpareDto createDto);
        Task UpdateAsync(UpdateWorkOrderSpareDto updateDto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<WorkOrderSpareResponseDto>> GetByWorkOrderAsync(Guid workOrderId);
        Task<IEnumerable<WorkOrderSpareResponseDto>> GetBySparePartAsync(Guid sparePartId);
        Task<WorkOrderSpareResponseDto?> GetByWorkOrderAndSparePartAsync(Guid workOrderId, Guid sparePartId);
    }
}