using AutoMapper;
using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Sla;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class SlaService : ISlaService
    {
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IVendorRepository _vendorRepository;
        private readonly IMapper _mapper;

        public SlaService(
            IWorkOrderRepository workOrderRepository,
            IAssetRepository assetRepository,
            IVendorRepository vendorRepository,
            IMapper mapper)
        {
            _workOrderRepository = workOrderRepository;
            _assetRepository = assetRepository;
            _vendorRepository = vendorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SlaReportDto>> GetSlaReportAsync(ReportFilterDto filter)
        {
            var workOrders = await _workOrderRepository.GetAllAsync();
            
            // Apply filters
            if (filter.StartDate.HasValue)
            {
                workOrders = workOrders.Where(w => w.CreatedDate >= filter.StartDate.Value);
            }
            
            if (filter.EndDate.HasValue)
            {
                workOrders = workOrders.Where(w => w.CreatedDate <= filter.EndDate.Value);
            }
            
            if (filter.AssetId.HasValue)
            {
                workOrders = workOrders.Where(w => w.AssetId == filter.AssetId);
            }
            
            if (filter.VendorId.HasValue)
            {
                workOrders = workOrders.Where(w => w.VendorId == filter.VendorId);
            }
            
            var workOrdersList = workOrders.ToList();
            
            var slaResults = new List<SlaReportDto>();
            
            foreach (var workOrder in workOrdersList)
            {
                var slaResult = await CalculateSlaForWorkOrder(workOrder);
                slaResults.Add(slaResult);
            }
            
            return slaResults;
        }

        public async Task<double> GetSlaCompliancePercentageAsync(ReportFilterDto filter)
        {
            var workOrders = await _workOrderRepository.GetAllAsync();
            
            // Apply filters
            if (filter.StartDate.HasValue)
            {
                workOrders = workOrders.Where(w => w.CreatedDate >= filter.StartDate.Value);
            }
            
            if (filter.EndDate.HasValue)
            {
                workOrders = workOrders.Where(w => w.CreatedDate <= filter.EndDate.Value);
            }
            
            if (filter.AssetId.HasValue)
            {
                workOrders = workOrders.Where(w => w.AssetId == filter.AssetId);
            }
            
            if (filter.VendorId.HasValue)
            {
                workOrders = workOrders.Where(w => w.VendorId == filter.VendorId);
            }
            
            var workOrdersList = workOrders.ToList();
            
            if (!workOrdersList.Any())
            {
                return 0.0;
            }
            
            var compliantWorkOrders = 0;
            foreach (var workOrder in workOrdersList)
            {
                var slaResult = await CalculateSlaForWorkOrder(workOrder);
                if (!slaResult.IsResponseBreached && !slaResult.IsResolutionBreached)
                {
                    compliantWorkOrders++;
                }
            }
            
            return (double)compliantWorkOrders / workOrdersList.Count * 100;
        }

        public async Task<SlaReportDto> GetSlaForWorkOrderAsync(Guid workOrderId)
        {
            var workOrder = await _workOrderRepository.GetByIdAsync(workOrderId);
            if (workOrder == null)
            {
                throw new KeyNotFoundException($"WorkOrder with ID {workOrderId} not found");
            }
            
            return await CalculateSlaForWorkOrder(workOrder);
        }

        public async Task<IEnumerable<SlaReportDto>> GetBreachedSlaReportAsync(ReportFilterDto filter)
        {
            var allSlaResults = await GetSlaReportAsync(filter);
            return allSlaResults.Where(s => s.IsResponseBreached || s.IsResolutionBreached);
        }

        private async Task<SlaReportDto> CalculateSlaForWorkOrder(WorkOrder workOrder)
        {
            // Get asset name if asset exists
            string assetName = null;
            if (workOrder.AssetId.HasValue)
            {
                var asset = await _assetRepository.GetByIdAsync(workOrder.AssetId.Value);
                assetName = asset?.Name;
            }

            // Get vendor name if vendor exists
            string vendorName = null;
            if (workOrder.VendorId.HasValue)
            {
                var vendor = await _vendorRepository.GetByIdAsync(workOrder.VendorId.Value);
                vendorName = vendor?.Name;
            }

            // Calculate response time (from creation to first assignment/closing)
            int responseTimeMinutes = 0;
            if (workOrder.AssignedToUserId.HasValue || workOrder.ClosedDate.HasValue)
            {
                var responseDate = workOrder.ClosedDate ?? 
                                  (workOrder.AssignedToUserId.HasValue ? workOrder.CreatedDate : (DateTime?)null);
                if (responseDate.HasValue)
                {
                    responseTimeMinutes = (int)(responseDate.Value - workOrder.CreatedDate).TotalMinutes;
                }
            }

            // Calculate resolution time (from creation to closure)
            int resolutionTimeMinutes = 0;
            if (workOrder.ClosedDate.HasValue)
            {
                resolutionTimeMinutes = (int)(workOrder.ClosedDate.Value - workOrder.CreatedDate).TotalMinutes;
            }

            // Use default SLA thresholds (these could be configurable in the future)
            int slaResponseThresholdMinutes = 30; // Default: 30 minutes to respond
            int slaResolutionThresholdMinutes = 240; // Default: 4 hours to resolve

            // Determine if SLA was breached
            bool isResponseBreached = responseTimeMinutes > slaResponseThresholdMinutes;
            bool isResolutionBreached = resolutionTimeMinutes > slaResolutionThresholdMinutes && workOrder.ClosedDate.HasValue;

            // Calculate breach duration
            int breachDurationMinutes = 0;
            if (isResolutionBreached)
            {
                breachDurationMinutes = resolutionTimeMinutes - slaResolutionThresholdMinutes;
            }

            // Get status name
            string statusName = workOrder.Status?.Name ?? "Unknown";

            return new SlaReportDto
            {
                WorkOrderId = workOrder.Id,
                WorkOrderNumber = workOrder.WorkOrderNumber,
                AssetName = assetName,
                VendorName = vendorName,
                CreatedDate = workOrder.CreatedDate,
                ResponseDate = workOrder.AssignedToUserId.HasValue ? workOrder.CreatedDate : workOrder.ClosedDate,
                ClosedDate = workOrder.ClosedDate,
                ResponseTimeMinutes = responseTimeMinutes,
                ResolutionTimeMinutes = resolutionTimeMinutes,
                SlaResponseThresholdMinutes = slaResponseThresholdMinutes,
                SlaResolutionThresholdMinutes = slaResolutionThresholdMinutes,
                IsResponseBreached = isResponseBreached,
                IsResolutionBreached = isResolutionBreached,
                BreachDurationMinutes = breachDurationMinutes,
                Status = statusName
            };
        }
    }
}