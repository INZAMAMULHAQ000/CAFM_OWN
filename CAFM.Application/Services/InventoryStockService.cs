using AutoMapper;
using CAFM.Application.DTOs.InventoryStock;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class InventoryStockService : IInventoryStockService
    {
        private readonly IInventoryStockRepository _repository;
        private readonly ISparePartRepository _sparePartRepository;
        private readonly IRepository<Location> _locationRepository;
        private readonly IInventoryTransactionRepository _transactionRepository;
        private readonly IMapper _mapper;

        public InventoryStockService(
            IInventoryStockRepository repository,
            ISparePartRepository sparePartRepository,
            IRepository<Location> locationRepository,
            IInventoryTransactionRepository transactionRepository,
            IMapper mapper)
        {
            _repository = repository;
            _sparePartRepository = sparePartRepository;
            _locationRepository = locationRepository;
            _transactionRepository = transactionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InventoryStockResponseDto>> GetAllAsync()
        {
            var stocks = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<InventoryStockResponseDto>>(stocks);
            foreach (var dto in dtos)
            {
                await EnrichInventoryStockDto(dto);
            }
            return dtos;
        }

        public async Task<InventoryStockResponseDto?> GetByIdAsync(Guid id)
        {
            var stock = await _repository.GetByIdAsync(id);
            if (stock == null) return null;

            var dto = _mapper.Map<InventoryStockResponseDto>(stock);
            await EnrichInventoryStockDto(dto);
            return dto;
        }

        public async Task<InventoryStockResponseDto> CreateAsync(CreateInventoryStockDto createDto)
        {
            // Check if stock record already exists for this spare part and location
            var existingStock = await _repository.GetBySparePartAndLocationAsync(createDto.SparePartId, createDto.LocationId);
            if (existingStock != null)
            {
                throw new InvalidOperationException($"Inventory stock already exists for spare part {createDto.SparePartId} at location {createDto.LocationId}");
            }

            // Check if spare part exists
            var sparePart = await _sparePartRepository.GetByIdAsync(createDto.SparePartId);
            if (sparePart == null) throw new KeyNotFoundException("Spare Part not found");

            // Check if location exists
            var location = await _locationRepository.GetByIdAsync(createDto.LocationId);
            if (location == null) throw new KeyNotFoundException("Location not found");

            var stock = _mapper.Map<InventoryStock>(createDto);
            var createdStock = await _repository.AddAsync(stock);

            var dto = _mapper.Map<InventoryStockResponseDto>(createdStock);
            await EnrichInventoryStockDto(dto);
            return dto;
        }

        public async Task UpdateAsync(UpdateInventoryStockDto updateDto)
        {
            var stock = await _repository.GetByIdAsync(updateDto.Id);
            if (stock == null) throw new KeyNotFoundException("Inventory Stock not found");

            _mapper.Map(updateDto, stock);
            stock.LastUpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(stock);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task<InventoryStockResponseDto?> GetBySparePartAndLocationAsync(Guid sparePartId, Guid locationId)
        {
            var stock = await _repository.GetBySparePartAndLocationAsync(sparePartId, locationId);
            if (stock == null) return null;

            var dto = _mapper.Map<InventoryStockResponseDto>(stock);
            await EnrichInventoryStockDto(dto);
            return dto;
        }

        public async Task<IEnumerable<InventoryStockResponseDto>> GetStockByLocationAsync(Guid locationId)
        {
            var stocks = await _repository.GetStockByLocationAsync(locationId);
            var dtos = _mapper.Map<IEnumerable<InventoryStockResponseDto>>(stocks);
            foreach (var dto in dtos)
            {
                await EnrichInventoryStockDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<InventoryStockResponseDto>> GetLowStockItemsAsync()
        {
            var stocks = await _repository.GetLowStockItemsAsync();
            var dtos = _mapper.Map<IEnumerable<InventoryStockResponseDto>>(stocks);
            foreach (var dto in dtos)
            {
                await EnrichInventoryStockDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<InventoryStockResponseDto>> GetStockBySparePartAsync(Guid sparePartId)
        {
            var stocks = await _repository.GetStockBySparePartAsync(sparePartId);
            var dtos = _mapper.Map<IEnumerable<InventoryStockResponseDto>>(stocks);
            foreach (var dto in dtos)
            {
                await EnrichInventoryStockDto(dto);
            }
            return dtos;
        }

        public async Task<InventoryStockResponseDto> UpdateStockAsync(Guid sparePartId, Guid locationId, int quantityChange, string? remarks = null, Guid? referenceId = null, ReferenceType referenceType = ReferenceType.Manual)
        {
            // Get or create stock record
            var stock = await _repository.GetBySparePartAndLocationAsync(sparePartId, locationId);
            if (stock == null)
            {
                // Create a new stock record if it doesn't exist
                var sparePart = await _sparePartRepository.GetByIdAsync(sparePartId);
                if (sparePart == null) throw new KeyNotFoundException("Spare Part not found");

                var location = await _locationRepository.GetByIdAsync(locationId);
                if (location == null) throw new KeyNotFoundException("Location not found");

                stock = new InventoryStock
                {
                    SparePartId = sparePartId,
                    LocationId = locationId,
                    QuantityOnHand = 0
                };
                stock = await _repository.AddAsync(stock);
            }

            // Check for negative stock after the change
            var newQuantity = stock.QuantityOnHand + quantityChange;
            if (newQuantity < 0)
            {
                throw new InvalidOperationException($"Cannot update stock. This would result in negative quantity: {newQuantity}");
            }

            // Update the stock quantity
            stock.QuantityOnHand = newQuantity;
            stock.LastUpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(stock);

            // Create a transaction record
            var transaction = new InventoryTransaction
            {
                SparePartId = sparePartId,
                InventoryStockId = stock.Id,
                Quantity = Math.Abs(quantityChange),
                ReferenceType = referenceType,
                ReferenceId = referenceId,
                Remarks = remarks ?? $"Stock adjustment: {quantityChange:+#;-#;0}",
                TransactionDate = DateTime.UtcNow
            };

            // Set the correct transaction type based on the change
            if (quantityChange > 0)
            {
                // Positive change is an addition/increase
                transaction.TransactionType = TransactionType.Adjustment;
            }
            else if (quantityChange < 0)
            {
                // Negative change is a deduction/decrease
                transaction.TransactionType = TransactionType.Adjustment;
            }

            await _transactionRepository.AddAsync(transaction);

            // Return the updated stock record
            var dto = _mapper.Map<InventoryStockResponseDto>(stock);
            await EnrichInventoryStockDto(dto);
            return dto;
        }

        private async Task EnrichInventoryStockDto(InventoryStockResponseDto dto)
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

            var location = await _locationRepository.GetByIdAsync(dto.LocationId);
            if (location != null)
            {
                dto.LocationName = location.Name;
            }
        }
    }
}