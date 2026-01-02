using CAFM.Application.DTOs.InventoryStock;
using CAFM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IInventoryStockService
    {
        Task<IEnumerable<InventoryStockResponseDto>> GetAllAsync();
        Task<InventoryStockResponseDto?> GetByIdAsync(Guid id);
        Task<InventoryStockResponseDto> CreateAsync(CreateInventoryStockDto createDto);
        Task UpdateAsync(UpdateInventoryStockDto updateDto);
        Task DeleteAsync(Guid id);
        Task<InventoryStockResponseDto?> GetBySparePartAndLocationAsync(Guid sparePartId, Guid locationId);
        Task<IEnumerable<InventoryStockResponseDto>> GetStockByLocationAsync(Guid locationId);
        Task<IEnumerable<InventoryStockResponseDto>> GetLowStockItemsAsync();
        Task<IEnumerable<InventoryStockResponseDto>> GetStockBySparePartAsync(Guid sparePartId);
        Task<InventoryStockResponseDto> UpdateStockAsync(Guid sparePartId, Guid locationId, int quantityChange, string? remarks = null, Guid? referenceId = null, ReferenceType referenceType = ReferenceType.Manual);
    }
}