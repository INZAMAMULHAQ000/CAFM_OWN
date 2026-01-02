using AutoMapper;
using CAFM.Application.DTOs.WorkOrderSpare;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class InventoryManagementService : IInventoryManagementService
    {
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly ISparePartRepository _sparePartRepository;
        private readonly IInventoryStockRepository _inventoryStockRepository;
        private readonly IInventoryTransactionRepository _inventoryTransactionRepository;
        private readonly IWorkOrderSpareRepository _workOrderSpareRepository;
        private readonly IWorkOrderSpareService _workOrderSpareService;
        private readonly IInventoryStockService _inventoryStockService;
        private readonly IMapper _mapper;

        public InventoryManagementService(
            IWorkOrderRepository workOrderRepository,
            ISparePartRepository sparePartRepository,
            IInventoryStockRepository inventoryStockRepository,
            IInventoryTransactionRepository inventoryTransactionRepository,
            IWorkOrderSpareRepository workOrderSpareRepository,
            IWorkOrderSpareService workOrderSpareService,
            IInventoryStockService inventoryStockService,
            IMapper mapper)
        {
            _workOrderRepository = workOrderRepository;
            _sparePartRepository = sparePartRepository;
            _inventoryStockRepository = inventoryStockRepository;
            _inventoryTransactionRepository = inventoryTransactionRepository;
            _workOrderSpareRepository = workOrderSpareRepository;
            _workOrderSpareService = workOrderSpareService;
            _inventoryStockService = inventoryStockService;
            _mapper = mapper;
        }

        public async Task<WorkOrderSpareResponseDto> IssueSpareToWorkOrderAsync(Guid workOrderId, Guid sparePartId, int quantity, string? remarks = null)
        {
            // Validate work order exists
            var workOrder = await _workOrderRepository.GetByIdAsync(workOrderId);
            if (workOrder == null) throw new KeyNotFoundException("Work Order not found");

            // Validate spare part exists
            var sparePart = await _sparePartRepository.GetByIdAsync(sparePartId);
            if (sparePart == null) throw new KeyNotFoundException("Spare Part not found");

            // Check if there's sufficient stock in any location
            // For simplicity, we'll look for stock at the work order's location
            var stock = await _inventoryStockRepository.GetBySparePartAndLocationAsync(sparePartId, workOrder.LocationId);
            if (stock == null)
            {
                throw new InvalidOperationException($"No stock available for spare part {sparePart.Name} at work order location");
            }

            if (stock.QuantityOnHand < quantity)
            {
                throw new InvalidOperationException($"Insufficient stock. Available: {stock.QuantityOnHand}, Requested: {quantity}");
            }

            // For now, we'll handle the operations without explicit transaction
            // In a real implementation, you would use a Unit of Work pattern or explicit DbContext transactions
            
            // Create inventory transaction for the issue
            var transactionEntity = new InventoryTransaction
            {
                SparePartId = sparePartId,
                InventoryStockId = stock.Id,
                TransactionType = TransactionType.Issue,
                Quantity = quantity,
                ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = workOrderId,
                Remarks = remarks ?? $"Issued to Work Order {workOrder.WorkOrderNumber}",
                TransactionDate = DateTime.UtcNow
            };
            await _inventoryTransactionRepository.AddAsync(transactionEntity);

            // Update stock quantity (reduce it)
            stock.QuantityOnHand -= quantity;
            stock.LastUpdatedAt = DateTime.UtcNow;
            await _inventoryStockRepository.UpdateAsync(stock);

            // Check if there's already a record for this work order and spare part
            var existingWorkOrderSpare = await _workOrderSpareRepository.GetByWorkOrderAndSparePartAsync(workOrderId, sparePartId);
            WorkOrderSpare workOrderSpare;

            if (existingWorkOrderSpare != null)
            {
                // If it exists, update the quantity
                existingWorkOrderSpare.QuantityUsed += quantity;
                await _workOrderSpareRepository.UpdateAsync(existingWorkOrderSpare);
                workOrderSpare = existingWorkOrderSpare;
            }
            else
            {
                // If it doesn't exist, create a new record
                workOrderSpare = new WorkOrderSpare
                {
                    WorkOrderId = workOrderId,
                    SparePartId = sparePartId,
                    QuantityUsed = quantity
                };
                workOrderSpare = await _workOrderSpareRepository.AddAsync(workOrderSpare);
            }

            // Return the work order spare record
            var dto = _mapper.Map<WorkOrderSpareResponseDto>(workOrderSpare);
            await EnrichWorkOrderSpareDto(dto);
            return dto;
        }

        public async Task<WorkOrderSpareResponseDto> ReturnSpareFromWorkOrderAsync(Guid workOrderId, Guid sparePartId, int quantity, string? remarks = null)
        {
            // Validate work order exists
            var workOrder = await _workOrderRepository.GetByIdAsync(workOrderId);
            if (workOrder == null) throw new KeyNotFoundException("Work Order not found");

            // Validate spare part exists
            var sparePart = await _sparePartRepository.GetByIdAsync(sparePartId);
            if (sparePart == null) throw new KeyNotFoundException("Spare Part not found");

            // Check if there's a record for this work order and spare part with sufficient quantity used
            var workOrderSpare = await _workOrderSpareRepository.GetByWorkOrderAndSparePartAsync(workOrderId, sparePartId);
            if (workOrderSpare == null)
            {
                throw new InvalidOperationException($"No spare part {sparePart.Name} assigned to work order {workOrder.WorkOrderNumber}");
            }

            if (workOrderSpare.QuantityUsed < quantity)
            {
                throw new InvalidOperationException($"Cannot return {quantity} units. Only {workOrderSpare.QuantityUsed} units were used in work order");
            }

            // For now, we'll handle the operations without explicit transaction
            // In a real implementation, you would use a Unit of Work pattern or explicit DbContext transactions
            
            // Create inventory transaction for the return
            var transactionEntity = new InventoryTransaction
            {
                SparePartId = sparePartId,
                // This should be the stock ID, but we need to get the stock record
                TransactionType = TransactionType.Return,
                Quantity = quantity,
                ReferenceType = ReferenceType.WorkOrder,
                ReferenceId = workOrderId,
                Remarks = remarks ?? $"Returned from Work Order {workOrder.WorkOrderNumber}",
                TransactionDate = DateTime.UtcNow
            };

            // Get the stock record for the return (add to the same location)
            var stock = await _inventoryStockRepository.GetBySparePartAndLocationAsync(sparePartId, workOrder.LocationId);
            if (stock == null)
            {
                // If no stock record exists at the work order location, create one with 0 quantity
                stock = new InventoryStock
                {
                    SparePartId = sparePartId,
                    LocationId = workOrder.LocationId,
                    QuantityOnHand = 0
                };
                stock = await _inventoryStockRepository.AddAsync(stock);
            }

            transactionEntity.InventoryStockId = stock.Id;
            await _inventoryTransactionRepository.AddAsync(transactionEntity);

            // Update stock quantity (increase it)
            stock.QuantityOnHand += quantity;
            stock.LastUpdatedAt = DateTime.UtcNow;
            await _inventoryStockRepository.UpdateAsync(stock);

            // Update the work order spare record
            workOrderSpare.QuantityUsed -= quantity;
            if (workOrderSpare.QuantityUsed < 0) workOrderSpare.QuantityUsed = 0; // Prevent negative quantities
            await _workOrderSpareRepository.UpdateAsync(workOrderSpare);

            // Return the updated work order spare record
            var dto = _mapper.Map<WorkOrderSpareResponseDto>(workOrderSpare);
            await EnrichWorkOrderSpareDto(dto);
            return dto;
        }

        public async Task<IEnumerable<WorkOrderSpareResponseDto>> GetSpareConsumptionByWorkOrderAsync(Guid workOrderId)
        {
            var workOrderSpares = await _workOrderSpareRepository.GetByWorkOrderAsync(workOrderId);
            var dtos = _mapper.Map<IEnumerable<WorkOrderSpareResponseDto>>(workOrderSpares);
            foreach (var dto in dtos)
            {
                await EnrichWorkOrderSpareDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<WorkOrderSpareResponseDto>> GetSpareConsumptionBySparePartAsync(Guid sparePartId)
        {
            var workOrderSpares = await _workOrderSpareRepository.GetBySparePartAsync(sparePartId);
            var dtos = _mapper.Map<IEnumerable<WorkOrderSpareResponseDto>>(workOrderSpares);
            foreach (var dto in dtos)
            {
                await EnrichWorkOrderSpareDto(dto);
            }
            return dtos;
        }

        private async Task EnrichWorkOrderSpareDto(WorkOrderSpareResponseDto dto)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(dto.WorkOrderId);
            if (workOrder != null)
            {
                dto.WorkOrderNumber = workOrder.WorkOrderNumber;
            }

            var sparePart = await _sparePartRepository.GetByIdAsync(dto.SparePartId);
            if (sparePart != null)
            {
                dto.SparePartName = sparePart.Name;
                dto.SparePartCode = sparePart.PartCode;
                
                var category = await _sparePartRepository.GetByIdAsync(sparePart.SpareCategoryId);
                if (category != null)
                {
                    dto.SpareCategoryName = category.Name;
                }
            }
        }
    }
}