using CAFM.Application.DTOs.InventoryTransaction;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IInventoryTransactionService
    {
        Task<IEnumerable<InventoryTransactionResponseDto>> GetAllAsync();
        Task<InventoryTransactionResponseDto?> GetByIdAsync(Guid id);
        Task<InventoryTransactionResponseDto> CreateAsync(CreateInventoryTransactionDto createDto);
        Task UpdateAsync(UpdateInventoryTransactionDto updateDto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<InventoryTransactionResponseDto>> GetTransactionsBySparePartAsync(Guid sparePartId);
        Task<IEnumerable<InventoryTransactionResponseDto>> GetTransactionsByWorkOrderAsync(Guid workOrderId);
        Task<IEnumerable<InventoryTransactionResponseDto>> GetTransactionsByLocationAsync(Guid locationId);
        Task<IEnumerable<InventoryTransactionResponseDto>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}