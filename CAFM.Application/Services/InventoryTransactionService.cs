using AutoMapper;
using CAFM.Application.DTOs.InventoryTransaction;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class InventoryTransactionService : IInventoryTransactionService
    {
        private readonly IInventoryTransactionRepository _repository;
        private readonly IInventoryStockRepository _stockRepository;
        private readonly ISparePartRepository _sparePartRepository;
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly IMapper _mapper;

        public InventoryTransactionService(
            IInventoryTransactionRepository repository,
            IInventoryStockRepository stockRepository,
            ISparePartRepository sparePartRepository,
            IWorkOrderRepository workOrderRepository,
            IMapper mapper)
        {
            _repository = repository;
            _stockRepository = stockRepository;
            _sparePartRepository = sparePartRepository;
            _workOrderRepository = workOrderRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InventoryTransactionResponseDto>> GetAllAsync()
        {
            var transactions = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<InventoryTransactionResponseDto>>(transactions);
            foreach (var dto in dtos)
            {
                await EnrichInventoryTransactionDto(dto);
            }
            return dtos;
        }

        public async Task<InventoryTransactionResponseDto?> GetByIdAsync(Guid id)
        {
            var transaction = await _repository.GetByIdAsync(id);
            if (transaction == null) return null;

            var dto = _mapper.Map<InventoryTransactionResponseDto>(transaction);
            await EnrichInventoryTransactionDto(dto);
            return dto;
        }

        public async Task<InventoryTransactionResponseDto> CreateAsync(CreateInventoryTransactionDto createDto)
        {
            // Validate spare part exists
            var sparePart = await _sparePartRepository.GetByIdAsync(createDto.SparePartId);
            if (sparePart == null) throw new KeyNotFoundException("Spare Part not found");

            // Validate inventory stock exists
            var stock = await _stockRepository.GetByIdAsync(createDto.InventoryStockId);
            if (stock == null) throw new KeyNotFoundException("Inventory Stock not found");

            // For Issue transactions, validate sufficient stock
            if ((TransactionType)createDto.TransactionType == TransactionType.Issue)
            {
                if (stock.QuantityOnHand < createDto.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient stock. Available: {stock.QuantityOnHand}, Requested: {createDto.Quantity}");
                }
            }

            // Validate reference if it's a WorkOrder reference
            if ((ReferenceType)createDto.ReferenceType == ReferenceType.WorkOrder && createDto.ReferenceId.HasValue)
            {
                var workOrder = await _workOrderRepository.GetByIdAsync(createDto.ReferenceId.Value);
                if (workOrder == null) throw new KeyNotFoundException("Work Order not found");
            }

            var transaction = _mapper.Map<InventoryTransaction>(createDto);
            var createdTransaction = await _repository.AddAsync(transaction);

            // Update stock based on transaction type
            await UpdateStockBasedOnTransaction(transaction);

            var dto = _mapper.Map<InventoryTransactionResponseDto>(createdTransaction);
            await EnrichInventoryTransactionDto(dto);
            return dto;
        }

        public async Task UpdateAsync(UpdateInventoryTransactionDto updateDto)
        {
            var transaction = await _repository.GetByIdAsync(updateDto.Id);
            if (transaction == null) throw new KeyNotFoundException("Inventory Transaction not found");

            // For transactions, we typically don't allow updates after creation
            // as they represent historical data. We could throw an exception here.
            throw new InvalidOperationException("Inventory transactions cannot be updated after creation.");
        }

        public async Task DeleteAsync(Guid id)
        {
            var transaction = await _repository.GetByIdAsync(id);
            if (transaction == null) throw new KeyNotFoundException("Inventory Transaction not found");

            // For transactions, we typically don't allow deletion
            // as they represent historical data. We could throw an exception here.
            throw new InvalidOperationException("Inventory transactions cannot be deleted.");
        }

        public async Task<IEnumerable<InventoryTransactionResponseDto>> GetTransactionsBySparePartAsync(Guid sparePartId)
        {
            var transactions = await _repository.GetTransactionsBySparePartAsync(sparePartId);
            var dtos = _mapper.Map<IEnumerable<InventoryTransactionResponseDto>>(transactions);
            foreach (var dto in dtos)
            {
                await EnrichInventoryTransactionDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<InventoryTransactionResponseDto>> GetTransactionsByWorkOrderAsync(Guid workOrderId)
        {
            var transactions = await _repository.GetTransactionsByWorkOrderAsync(workOrderId);
            var dtos = _mapper.Map<IEnumerable<InventoryTransactionResponseDto>>(transactions);
            foreach (var dto in dtos)
            {
                await EnrichInventoryTransactionDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<InventoryTransactionResponseDto>> GetTransactionsByLocationAsync(Guid locationId)
        {
            var transactions = await _repository.GetTransactionsByLocationAsync(locationId);
            var dtos = _mapper.Map<IEnumerable<InventoryTransactionResponseDto>>(transactions);
            foreach (var dto in dtos)
            {
                await EnrichInventoryTransactionDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<InventoryTransactionResponseDto>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var transactions = await _repository.GetTransactionsByDateRangeAsync(startDate, endDate);
            var dtos = _mapper.Map<IEnumerable<InventoryTransactionResponseDto>>(transactions);
            foreach (var dto in dtos)
            {
                await EnrichInventoryTransactionDto(dto);
            }
            return dtos;
        }

        private async Task UpdateStockBasedOnTransaction(InventoryTransaction transaction)
        {
            var stock = await _stockRepository.GetByIdAsync(transaction.InventoryStockId);
            if (stock == null) throw new KeyNotFoundException("Inventory Stock not found");

            // Update stock based on transaction type
            switch (transaction.TransactionType)
            {
                case TransactionType.Issue:
                    stock.QuantityOnHand -= transaction.Quantity;
                    break;
                case TransactionType.Return:
                    stock.QuantityOnHand += transaction.Quantity;
                    break;
                case TransactionType.Adjustment:
                    // For adjustment, the quantity change depends on the context
                    // If it's a positive adjustment, increase stock; if negative, decrease stock
                    // For now, we'll assume positive adjustment means increase
                    stock.QuantityOnHand += transaction.Quantity;
                    break;
            }

            if (stock.QuantityOnHand < 0)
            {
                throw new InvalidOperationException("Stock quantity cannot be negative after transaction.");
            }

            stock.LastUpdatedAt = DateTime.UtcNow;
            await _stockRepository.UpdateAsync(stock);
        }

        private async Task EnrichInventoryTransactionDto(InventoryTransactionResponseDto dto)
        {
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

            // Set transaction type name
            dto.TransactionTypeName = ((TransactionType)dto.TransactionType).ToString();
            dto.ReferenceTypeName = ((ReferenceType)dto.ReferenceType).ToString();
        }
    }
}