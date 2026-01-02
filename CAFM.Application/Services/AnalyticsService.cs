using AutoMapper;
using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.DTOs.Inventory;
using CAFM.Application.DTOs.Sla;
using CAFM.Application.DTOs.Vendor;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CAFM.Application.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IVendorRepository _vendorRepository;
        private readonly IContractAssetRepository _contractAssetRepository;
        private readonly IWorkOrderSpareRepository _workOrderSpareRepository;
        private readonly ISparePartRepository _sparePartRepository;
        private readonly IInventoryStockRepository _inventoryStockRepository;
        private readonly IMapper _mapper;

        public AnalyticsService(
            IWorkOrderRepository workOrderRepository,
            IAssetRepository assetRepository,
            IVendorRepository vendorRepository,
            IContractAssetRepository contractAssetRepository,
            IWorkOrderSpareRepository workOrderSpareRepository,
            ISparePartRepository sparePartRepository,
            IInventoryStockRepository inventoryStockRepository,
            IMapper mapper)
        {
            _workOrderRepository = workOrderRepository;
            _assetRepository = assetRepository;
            _vendorRepository = vendorRepository;
            _contractAssetRepository = contractAssetRepository;
            _workOrderSpareRepository = workOrderSpareRepository;
            _sparePartRepository = sparePartRepository;
            _inventoryStockRepository = inventoryStockRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AssetAnalyticsDto>> GetAssetAnalyticsAsync(ReportFilterDto filter)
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
            
            var workOrdersList = workOrders.ToList();
            
            var assetGroups = workOrdersList
                .Where(w => w.AssetId.HasValue)
                .GroupBy(w => w.AssetId.Value)
                .ToList();
            
            var assetAnalytics = new List<AssetAnalyticsDto>();
            
            foreach (var assetGroup in assetGroups)
            {
                var assetWorkOrders = assetGroup.ToList();
                var asset = await _assetRepository.GetByIdAsync(assetGroup.Key);
                
                // Calculate MTBF (Mean Time Between Failures)
                var breakdownWorkOrders = assetWorkOrders
                    .Where(wo => wo.WorkOrderType == WorkOrderType.Breakdown && wo.ClosedDate.HasValue)
                    .OrderBy(wo => wo.CreatedDate)
                    .ToList();
                
                var mtbfHours = 0.0;
                if (breakdownWorkOrders.Count > 1)
                {
                    var totalIntervalHours = 0.0;
                    for (int i = 1; i < breakdownWorkOrders.Count; i++)
                    {
                        totalIntervalHours += (breakdownWorkOrders[i].CreatedDate - breakdownWorkOrders[i - 1].CreatedDate).TotalHours;
                    }
                    mtbfHours = totalIntervalHours / (breakdownWorkOrders.Count - 1);
                }
                
                // Calculate MTTR (Mean Time To Repair)
                var repairWorkOrders = assetWorkOrders
                    .Where(wo => wo.ClosedDate.HasValue)
                    .ToList();
                
                var mttrHours = 0.0;
                if (repairWorkOrders.Any())
                {
                    var totalRepairHours = repairWorkOrders
                        .Sum(wo => (wo.ClosedDate.Value - wo.CreatedDate).TotalHours);
                    mttrHours = totalRepairHours / repairWorkOrders.Count;
                }
                
                // Calculate total maintenance cost
                var totalMaintenanceCost = 0m;
                foreach (var wo in assetWorkOrders)
                {
                    var spareParts = await _workOrderSpareRepository.FindAsync(s => s.WorkOrderId == wo.Id);
                    foreach (var spare in spareParts)
                    {
                        // Placeholder cost - in real implementation, get actual cost from SparePart
                        totalMaintenanceCost += spare.QuantityUsed * 10m; // Placeholder cost
                    }
                }
                
                // Check if asset is under AMC
                var isUnderAmc = false;
                var contractAssets = await _contractAssetRepository.FindAsync(ca => ca.AssetId == assetGroup.Key);
                if (contractAssets.Any())
                {
                    var activeContract = contractAssets.FirstOrDefault(ca => 
                        ca.Contract.StartDate <= DateTime.UtcNow && 
                        ca.Contract.EndDate >= DateTime.UtcNow);
                    isUnderAmc = activeContract != null;
                }
                
                // Count different types of work orders
                var totalBreakdowns = assetWorkOrders.Count(wo => wo.WorkOrderType == WorkOrderType.Breakdown);
                var totalReactiveWorkOrders = assetWorkOrders.Count(wo => wo.WorkOrderType == WorkOrderType.Breakdown);
                var totalPpmWorkOrders = assetWorkOrders.Count(wo => wo.WorkOrderType == WorkOrderType.Preventive);
                
                // Calculate downtime hours
                var downtimeHours = assetWorkOrders
                    .Where(wo => wo.WorkOrderType == WorkOrderType.Breakdown && wo.ClosedDate.HasValue)
                    .Sum(wo => (int)(wo.ClosedDate.Value - wo.CreatedDate).TotalHours);
                
                assetAnalytics.Add(new AssetAnalyticsDto
                {
                    AssetId = assetGroup.Key,
                    AssetName = asset?.Name ?? "Unknown",
                    MtbfHours = mtbfHours,
                    MttrHours = mttrHours,
                    TotalMaintenanceCost = totalMaintenanceCost,
                    IsUnderAmc = isUnderAmc,
                    TotalBreakdowns = totalBreakdowns,
                    TotalReactiveWorkOrders = totalReactiveWorkOrders,
                    TotalPpmWorkOrders = totalPpmWorkOrders,
                    DowntimeHours = downtimeHours
                });
            }
            
            return assetAnalytics;
        }

        public async Task<IEnumerable<VendorPerformanceDto>> GetVendorAnalyticsAsync(ReportFilterDto filter)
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
            
            if (filter.VendorId.HasValue)
            {
                workOrders = workOrders.Where(w => w.VendorId == filter.VendorId);
            }
            
            var workOrdersList = workOrders.ToList();
            
            var vendorGroups = workOrdersList
                .Where(w => w.VendorId.HasValue)
                .GroupBy(w => w.VendorId.Value)
                .ToList();
            
            var vendorAnalytics = new List<VendorPerformanceDto>();
            
            foreach (var vendorGroup in vendorGroups)
            {
                var vendorWorkOrders = vendorGroup.ToList();
                var vendor = await _vendorRepository.GetByIdAsync(vendorGroup.Key);
                
                // Calculate response time metrics
                var responseTimes = new List<double>();
                foreach (var wo in vendorWorkOrders)
                {
                    if (wo.AssignedToUserId.HasValue || wo.ClosedDate.HasValue)
                    {
                        var responseDate = wo.ClosedDate ?? 
                                          (wo.AssignedToUserId.HasValue ? wo.CreatedDate : (DateTime?)null);
                        if (responseDate.HasValue)
                        {
                            responseTimes.Add((responseDate.Value - wo.CreatedDate).TotalHours);
                        }
                    }
                }
                
                // Calculate resolution time metrics
                var resolutionTimes = vendorWorkOrders
                    .Where(wo => wo.ClosedDate.HasValue)
                    .Select(wo => (wo.ClosedDate.Value - wo.CreatedDate).TotalHours)
                    .ToList();
                
                // Calculate SLA compliance
                var compliantWorkOrders = 0;
                foreach (var wo in vendorWorkOrders)
                {
                    var slaResult = await CalculateSlaForWorkOrder(wo);
                    if (!slaResult.IsResponseBreached && !slaResult.IsResolutionBreached)
                    {
                        compliantWorkOrders++;
                    }
                }
                
                // Calculate total cost (from spare parts used)
                var totalCost = 0m;
                foreach (var wo in vendorWorkOrders)
                {
                    var spareParts = await _workOrderSpareRepository.FindAsync(s => s.WorkOrderId == wo.Id);
                    foreach (var spare in spareParts)
                    {
                        // Placeholder cost - in real implementation, get actual cost from SparePart
                        totalCost += spare.QuantityUsed * 10m; // Placeholder cost
                    }
                }
                
                var avgResponseTime = responseTimes.Any() ? responseTimes.Average() : 0;
                var avgResolutionTime = resolutionTimes.Any() ? resolutionTimes.Average() : 0;
                var slaCompliancePercentage = vendorWorkOrders.Any() ? 
                    (double)compliantWorkOrders / vendorWorkOrders.Count * 100 : 0;
                
                vendorAnalytics.Add(new VendorPerformanceDto
                {
                    VendorId = vendorGroup.Key,
                    VendorName = vendor?.Name ?? "Unknown",
                    SlaCompliancePercentage = slaCompliancePercentage,
                    AvgResponseTimeHours = avgResponseTime,
                    AvgResolutionTimeHours = avgResolutionTime,
                    RepeatFailures = 0, // Placeholder - would require more complex logic to identify repeat failures
                    TotalCost = totalCost,
                    WorkOrderCount = vendorWorkOrders.Count
                });
            }
            
            return vendorAnalytics;
        }

        public async Task<IEnumerable<InventoryAnalyticsDto>> GetInventoryAnalyticsAsync(ReportFilterDto filter)
        {
            var spareParts = await _sparePartRepository.GetAllAsync();
            var workOrderSpares = await _workOrderSpareRepository.GetAllAsync();
            var workOrders = await _workOrderRepository.GetAllAsync();
            
            // Join work order spares with work orders to apply date filters
            var workOrderSpareData = workOrderSpares
                .Join(workOrders,
                      wos => wos.WorkOrderId,
                      wo => wo.Id,
                      (wos, wo) => new { WorkOrderSpare = wos, WorkOrder = wo })
                .ToList();
            
            // Apply filters
            if (filter.StartDate.HasValue)
            {
                workOrderSpareData = workOrderSpareData.Where(w => w.WorkOrder.CreatedDate >= filter.StartDate.Value).ToList();
            }
            
            if (filter.EndDate.HasValue)
            {
                workOrderSpareData = workOrderSpareData.Where(w => w.WorkOrder.CreatedDate <= filter.EndDate.Value).ToList();
            }
            
            var inventoryAnalytics = new List<InventoryAnalyticsDto>();
            
            foreach (var sparePart in spareParts)
            {
                // Get consumption data for this spare part
                var sparePartUsage = workOrderSpareData
                    .Where(w => w.WorkOrderSpare.SparePartId == sparePart.Id)
                    .ToList();
                
                var totalConsumed = sparePartUsage.Sum(w => w.WorkOrderSpare.QuantityUsed);
                var totalCost = sparePartUsage.Sum(w => w.WorkOrderSpare.QuantityUsed * 10m); // Placeholder cost
                
                // Get current stock
                var inventoryStock = await _inventoryStockRepository.FindAsync(s => s.SparePartId == sparePart.Id);
                var currentStock = inventoryStock.Any() ? inventoryStock.Sum(s => s.QuantityOnHand) : 0;
                
                // Determine if fast moving (arbitrary threshold)
                var monthlyConsumption = filter.StartDate.HasValue && filter.EndDate.HasValue ?
                    (int)(totalConsumed / Math.Max(1, (filter.EndDate.Value - filter.StartDate.Value).TotalDays / 30)) : 0;
                
                var isFastMoving = monthlyConsumption > 10; // Arbitrary threshold
                var isDeadStock = totalConsumed == 0 && currentStock > 0;
                
                // Calculate cost leakage (unused stock with high value)
                var costLeakage = isDeadStock ? currentStock * 10m : 0m; // Placeholder calculation
                
                inventoryAnalytics.Add(new InventoryAnalyticsDto
                {
                    SparePartId = sparePart.Id,
                    SparePartName = sparePart.Name,
                    PartCode = sparePart.PartCode,
                    TotalConsumed = totalConsumed,
                    TotalCost = totalCost,
                    CurrentStock = currentStock,
                    IsFastMoving = isFastMoving,
                    IsDeadStock = isDeadStock,
                    MonthlyConsumption = monthlyConsumption,
                    CostLeakage = costLeakage
                });
            }
            
            return inventoryAnalytics;
        }

        public async Task<AssetAnalyticsDto> GetAssetAnalyticsByIdAsync(Guid assetId, ReportFilterDto filter)
        {
            var allAssetAnalytics = await GetAssetAnalyticsAsync(filter);
            return allAssetAnalytics.FirstOrDefault(a => a.AssetId == assetId);
        }

        public async Task<VendorPerformanceDto> GetVendorAnalyticsByIdAsync(Guid vendorId, ReportFilterDto filter)
        {
            var allVendorAnalytics = await GetVendorAnalyticsAsync(filter);
            return allVendorAnalytics.FirstOrDefault(v => v.VendorId == vendorId);
        }

        public async Task<InventoryAnalyticsDto> GetInventoryAnalyticsByIdAsync(Guid sparePartId, ReportFilterDto filter)
        {
            var allInventoryAnalytics = await GetInventoryAnalyticsAsync(filter);
            return allInventoryAnalytics.FirstOrDefault(i => i.SparePartId == sparePartId);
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