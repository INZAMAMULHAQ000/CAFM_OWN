using AutoMapper;
using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.DTOs.Dashboard;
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
    public class DashboardService : IDashboardService
    {
        private readonly IWorkOrderRepository _workOrderRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IVendorRepository _vendorRepository;
        private readonly IInventoryStockRepository _inventoryStockRepository;
        private readonly IWorkOrderSpareRepository _workOrderSpareRepository;
        private readonly IMapper _mapper;

        public DashboardService(
            IWorkOrderRepository workOrderRepository,
            IAssetRepository assetRepository,
            IVendorRepository vendorRepository,
            IInventoryStockRepository inventoryStockRepository,
            IWorkOrderSpareRepository workOrderSpareRepository,
            IMapper mapper)
        {
            _workOrderRepository = workOrderRepository;
            _assetRepository = assetRepository;
            _vendorRepository = vendorRepository;
            _inventoryStockRepository = inventoryStockRepository;
            _workOrderSpareRepository = workOrderSpareRepository;
            _mapper = mapper;
        }

        public async Task<WorkOrderMetricsDto> GetWorkOrderMetricsAsync(ReportFilterDto filter)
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
            var totalCount = workOrdersList.Count;
            
            // Count open vs closed work orders
            var openCount = workOrdersList.Count(w => w.Status?.Name?.ToLower() == "open" || 
                                                    w.Status?.Name?.ToLower() == "pending" || 
                                                    w.Status?.Name?.ToLower() == "assigned");
            var closedCount = totalCount - openCount;
            
            // Count PPM vs Reactive work orders
            var ppmCount = workOrdersList.Count(w => w.WorkOrderType == WorkOrderType.Preventive);
            var reactiveCount = workOrdersList.Count(w => w.WorkOrderType == WorkOrderType.Breakdown);
            
            // Calculate SLA compliance percentage
            var slaService = new SlaService(null, _assetRepository, _vendorRepository, _mapper);
            double slaCompliancePercentage = await GetSlaCompliancePercentageForWorkOrders(workOrdersList);

            return new WorkOrderMetricsDto
            {
                OpenCount = openCount,
                ClosedCount = closedCount,
                SlaCompliancePercentage = slaCompliancePercentage,
                PpmCount = ppmCount,
                ReactiveCount = reactiveCount,
                TotalCount = totalCount
            };
        }

        public async Task<IEnumerable<DashboardMetricDto>> GetDashboardMetricsAsync(ReportFilterDto filter)
        {
            var metrics = new List<DashboardMetricDto>();
            
            // Work order metrics
            var workOrderMetrics = await GetWorkOrderMetricsAsync(filter);
            metrics.Add(new DashboardMetricDto 
            { 
                Key = "total_work_orders", 
                Value = workOrderMetrics.TotalCount, 
                Period = "current", 
                Category = "work_orders" 
            });
            metrics.Add(new DashboardMetricDto 
            { 
                Key = "open_work_orders", 
                Value = workOrderMetrics.OpenCount, 
                Period = "current", 
                Category = "work_orders" 
            });
            metrics.Add(new DashboardMetricDto 
            { 
                Key = "closed_work_orders", 
                Value = workOrderMetrics.ClosedCount, 
                Period = "current", 
                Category = "work_orders" 
            });
            metrics.Add(new DashboardMetricDto 
            { 
                Key = "sla_compliance_percentage", 
                Value = workOrderMetrics.SlaCompliancePercentage, 
                Period = "current", 
                Category = "sla" 
            });
            metrics.Add(new DashboardMetricDto 
            { 
                Key = "ppm_vs_reactive_ratio", 
                Value = workOrderMetrics.PpmCount > 0 ? (double)workOrderMetrics.PpmCount / workOrderMetrics.ReactiveCount : 0, 
                Period = "current", 
                Category = "maintenance" 
            });

            // Vendor performance metrics
            var vendorMetrics = await GetVendorPerformanceMetricsAsync(filter);
            metrics.Add(new DashboardMetricDto 
            { 
                Key = "top_performing_vendor", 
                Value = vendorMetrics.FirstOrDefault()?.VendorName ?? "N/A", 
                Period = "current", 
                Category = "vendors" 
            });

            // Inventory metrics
            var inventoryMetrics = await GetInventoryConsumptionTrendsAsync(filter);
            metrics.Add(new DashboardMetricDto 
            { 
                Key = "total_consumption", 
                Value = inventoryMetrics.Sum(t => t.TotalItemsConsumed), 
                Period = "current", 
                Category = "inventory" 
            });

            return metrics;
        }

        public async Task<IEnumerable<VendorPerformanceDto>> GetVendorPerformanceMetricsAsync(ReportFilterDto filter)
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
            
            var vendorMetrics = new List<VendorPerformanceDto>();
            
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
                        // Assuming we can get the spare part cost somehow
                        // For now, we'll need to implement a method to get spare part cost
                        totalCost += spare.QuantityUsed * 10; // Placeholder cost
                    }
                }
                
                var avgResponseTime = responseTimes.Any() ? responseTimes.Average() : 0;
                var avgResolutionTime = resolutionTimes.Any() ? resolutionTimes.Average() : 0;
                var slaCompliancePercentage = vendorWorkOrders.Any() ? 
                    (double)compliantWorkOrders / vendorWorkOrders.Count * 100 : 0;
                
                vendorMetrics.Add(new VendorPerformanceDto
                {
                    VendorId = vendorGroup.Key,
                    VendorName = vendor?.Name ?? "Unknown",
                    SlaCompliancePercentage = slaCompliancePercentage,
                    AvgResponseTimeHours = avgResponseTime,
                    AvgResolutionTimeHours = avgResolutionTime,
                    RepeatFailures = 0, // Placeholder - would require more complex logic
                    TotalCost = totalCost,
                    WorkOrderCount = vendorWorkOrders.Count
                });
            }
            
            return vendorMetrics;
        }

        public async Task<IEnumerable<AssetDowntimeRankingDto>> GetAssetDowntimeRankingAsync(ReportFilterDto filter)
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
            
            var workOrdersList = workOrders.ToList();
            
            var assetGroups = workOrdersList
                .Where(w => w.AssetId.HasValue)
                .GroupBy(w => w.AssetId.Value)
                .ToList();
            
            var assetDowntimeMetrics = new List<AssetDowntimeRankingDto>();
            
            foreach (var assetGroup in assetGroups)
            {
                var assetWorkOrders = assetGroup.ToList();
                var asset = await _assetRepository.GetByIdAsync(assetGroup.Key);
                
                // Calculate total downtime (from breakdown work orders)
                var breakdownWorkOrders = assetWorkOrders
                    .Where(wo => wo.WorkOrderType == WorkOrderType.Breakdown && wo.ClosedDate.HasValue)
                    .ToList();
                
                var totalDowntimeHours = 0;
                foreach (var wo in breakdownWorkOrders)
                {
                    // Assuming downtime is the time from creation to closure
                    totalDowntimeHours += (int)(wo.ClosedDate.Value - wo.CreatedDate).TotalHours;
                }
                
                var avgDowntimePerBreakdown = breakdownWorkOrders.Any() ? 
                    (double)totalDowntimeHours / breakdownWorkOrders.Count : 0;
                
                assetDowntimeMetrics.Add(new AssetDowntimeRankingDto
                {
                    AssetId = assetGroup.Key,
                    AssetName = asset?.Name ?? "Unknown",
                    DowntimeHours = totalDowntimeHours,
                    TotalBreakdowns = breakdownWorkOrders.Count,
                    AvgDowntimePerBreakdownHours = avgDowntimePerBreakdown
                });
            }
            
            // Sort by downtime hours (descending)
            return assetDowntimeMetrics.OrderByDescending(a => a.DowntimeHours);
        }

        public async Task<IEnumerable<InventoryConsumptionTrendDto>> GetInventoryConsumptionTrendsAsync(ReportFilterDto filter)
        {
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
            
            if (filter.AssetId.HasValue)
            {
                workOrderSpareData = workOrderSpareData.Where(w => w.WorkOrder.AssetId == filter.AssetId).ToList();
            }
            
            if (filter.VendorId.HasValue)
            {
                workOrderSpareData = workOrderSpareData.Where(w => w.WorkOrder.VendorId == filter.VendorId).ToList();
            }
            
            // Group by month for trends
            var monthlyTrends = workOrderSpareData
                .GroupBy(w => new { 
                    Year = w.WorkOrder.CreatedDate.Year, 
                    Month = w.WorkOrder.CreatedDate.Month 
                })
                .Select(g => new InventoryConsumptionTrendDto
                {
                    Period = $"{g.Key.Year}-{g.Key.Month:D2}",
                    PeriodStart = new DateTime(g.Key.Year, g.Key.Month, 1),
                    TotalItemsConsumed = g.Sum(w => w.WorkOrderSpare.QuantityUsed),
                    TotalCost = g.Sum(w => w.WorkOrderSpare.QuantityUsed * 10), // Placeholder cost
                    SparePartCount = g.Select(w => w.WorkOrderSpare.SparePartId).Distinct().Count()
                })
                .OrderBy(t => t.PeriodStart)
                .ToList();
            
            return monthlyTrends;
        }

        private async Task<double> GetSlaCompliancePercentageForWorkOrders(List<WorkOrder> workOrders)
        {
            if (!workOrders.Any())
            {
                return 0.0;
            }
            
            var compliantWorkOrders = 0;
            foreach (var workOrder in workOrders)
            {
                var slaResult = await CalculateSlaForWorkOrder(workOrder);
                if (!slaResult.IsResponseBreached && !slaResult.IsResolutionBreached)
                {
                    compliantWorkOrders++;
                }
            }
            
            return (double)compliantWorkOrders / workOrders.Count * 100;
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