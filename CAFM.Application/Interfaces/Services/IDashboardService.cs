using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Dashboard;
using CAFM.Application.DTOs.Vendor;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.DTOs.Inventory;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<WorkOrderMetricsDto> GetWorkOrderMetricsAsync(ReportFilterDto filter);
        Task<IEnumerable<DashboardMetricDto>> GetDashboardMetricsAsync(ReportFilterDto filter);
        Task<IEnumerable<VendorPerformanceDto>> GetVendorPerformanceMetricsAsync(ReportFilterDto filter);
        Task<IEnumerable<AssetDowntimeRankingDto>> GetAssetDowntimeRankingAsync(ReportFilterDto filter);
        Task<IEnumerable<InventoryConsumptionTrendDto>> GetInventoryConsumptionTrendsAsync(ReportFilterDto filter);
    }
}