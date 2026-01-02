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
    public class WorkOrderSpareService : IWorkOrderSpareService
    {
        private readonly IWorkOrderSpareRepository _repository;
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly ISparePartRepository _sparePartRepository;
        private readonly IMapper _mapper;

        public WorkOrderSpareService(
            IWorkOrderSpareRepository repository,
            IWorkOrderRepository workOrderRepository,
            ISparePartRepository sparePartRepository,
            IMapper mapper)
        {
            _repository = repository;
            _workOrderRepository = workOrderRepository;
            _sparePartRepository = sparePartRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<WorkOrderSpareResponseDto>> GetAllAsync()
        {
            var workOrderSpares = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<WorkOrderSpareResponseDto>>(workOrderSpares);
            foreach (var dto in dtos)
            {
                await EnrichWorkOrderSpareDto(dto);
            }
            return dtos;
        }

        public async Task<WorkOrderSpareResponseDto?> GetByIdAsync(Guid id)
        {
            var workOrderSpare = await _repository.GetByIdAsync(id);
            if (workOrderSpare == null) return null;

            var dto = _mapper.Map<WorkOrderSpareResponseDto>(workOrderSpare);
            await EnrichWorkOrderSpareDto(dto);
            return dto;
        }

        public async Task<WorkOrderSpareResponseDto> CreateAsync(CreateWorkOrderSpareDto createDto)
        {
            // Validate work order exists
            var workOrder = await _workOrderRepository.GetByIdAsync(createDto.WorkOrderId);
            if (workOrder == null) throw new KeyNotFoundException("Work Order not found");

            // Validate spare part exists
            var sparePart = await _sparePartRepository.GetByIdAsync(createDto.SparePartId);
            if (sparePart == null) throw new KeyNotFoundException("Spare Part not found");

            // Check if this work order already has this spare part assigned
            var existing = await _repository.GetByWorkOrderAndSparePartAsync(createDto.WorkOrderId, createDto.SparePartId);
            if (existing != null)
            {
                throw new InvalidOperationException($"Spare part {createDto.SparePartId} is already assigned to work order {createDto.WorkOrderId}");
            }

            var workOrderSpare = _mapper.Map<WorkOrderSpare>(createDto);
            var createdWorkOrderSpare = await _repository.AddAsync(workOrderSpare);

            var dto = _mapper.Map<WorkOrderSpareResponseDto>(createdWorkOrderSpare);
            await EnrichWorkOrderSpareDto(dto);
            return dto;
        }

        public async Task UpdateAsync(UpdateWorkOrderSpareDto updateDto)
        {
            var workOrderSpare = await _repository.GetByIdAsync(updateDto.Id);
            if (workOrderSpare == null) throw new KeyNotFoundException("Work Order Spare not found");

            _mapper.Map(updateDto, workOrderSpare);
            await _repository.UpdateAsync(workOrderSpare);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.SoftDeleteAsync(id);
        }

        public async Task<IEnumerable<WorkOrderSpareResponseDto>> GetByWorkOrderAsync(Guid workOrderId)
        {
            var workOrderSpares = await _repository.GetByWorkOrderAsync(workOrderId);
            var dtos = _mapper.Map<IEnumerable<WorkOrderSpareResponseDto>>(workOrderSpares);
            foreach (var dto in dtos)
            {
                await EnrichWorkOrderSpareDto(dto);
            }
            return dtos;
        }

        public async Task<IEnumerable<WorkOrderSpareResponseDto>> GetBySparePartAsync(Guid sparePartId)
        {
            var workOrderSpares = await _repository.GetBySparePartAsync(sparePartId);
            var dtos = _mapper.Map<IEnumerable<WorkOrderSpareResponseDto>>(workOrderSpares);
            foreach (var dto in dtos)
            {
                await EnrichWorkOrderSpareDto(dto);
            }
            return dtos;
        }

        public async Task<WorkOrderSpareResponseDto?> GetByWorkOrderAndSparePartAsync(Guid workOrderId, Guid sparePartId)
        {
            var workOrderSpare = await _repository.GetByWorkOrderAndSparePartAsync(workOrderId, sparePartId);
            if (workOrderSpare == null) return null;

            var dto = _mapper.Map<WorkOrderSpareResponseDto>(workOrderSpare);
            await EnrichWorkOrderSpareDto(dto);
            return dto;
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