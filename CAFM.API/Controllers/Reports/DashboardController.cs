using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.DTOs.Dashboard;
using CAFM.Application.DTOs.Inventory;
using CAFM.Application.DTOs.Vendor;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.Reports
{
    [ApiController]
    [Route("api/reports/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("metrics")]
        public async Task<ActionResult<WorkOrderMetricsDto>> GetWorkOrderMetrics([FromQuery] ReportFilterDto filter)
        {
            var metrics = await _dashboardService.GetWorkOrderMetricsAsync(filter);
            return Ok(metrics);
        }

        [HttpGet("dashboard-metrics")]
        public async Task<ActionResult<IEnumerable<DashboardMetricDto>>> GetDashboardMetrics([FromQuery] ReportFilterDto filter)
        {
            var metrics = await _dashboardService.GetDashboardMetricsAsync(filter);
            return Ok(metrics);
        }

        [HttpGet("vendor-performance")]
        public async Task<ActionResult<IEnumerable<VendorPerformanceDto>>> GetVendorPerformanceMetrics([FromQuery] ReportFilterDto filter)
        {
            var metrics = await _dashboardService.GetVendorPerformanceMetricsAsync(filter);
            return Ok(metrics);
        }

        [HttpGet("asset-downtime-ranking")]
        public async Task<ActionResult<IEnumerable<AssetDowntimeRankingDto>>> GetAssetDowntimeRanking([FromQuery] ReportFilterDto filter)
        {
            var ranking = await _dashboardService.GetAssetDowntimeRankingAsync(filter);
            return Ok(ranking);
        }

        [HttpGet("inventory-trends")]
        public async Task<ActionResult<IEnumerable<InventoryConsumptionTrendDto>>> GetInventoryConsumptionTrends([FromQuery] ReportFilterDto filter)
        {
            var trends = await _dashboardService.GetInventoryConsumptionTrendsAsync(filter);
            return Ok(trends);
        }
    }
}