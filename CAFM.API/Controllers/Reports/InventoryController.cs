using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Inventory;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.Reports
{
    [ApiController]
    [Route("api/reports/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        public InventoryController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryAnalyticsDto>>> GetInventoryAnalytics([FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetInventoryAnalyticsAsync(filter);
            return Ok(analytics);
        }

        [HttpGet("{sparePartId}")]
        public async Task<ActionResult<InventoryAnalyticsDto>> GetInventoryAnalyticsById(Guid sparePartId, [FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetInventoryAnalyticsByIdAsync(sparePartId, filter);
            if (analytics == null) return NotFound();
            return Ok(analytics);
        }

        [HttpGet("fast-moving")]
        public async Task<ActionResult<IEnumerable<InventoryAnalyticsDto>>> GetFastMovingSpares([FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetInventoryAnalyticsAsync(filter);
            var fastMoving = analytics.Where(i => i.IsFastMoving);
            return Ok(fastMoving);
        }

        [HttpGet("dead-stock")]
        public async Task<ActionResult<IEnumerable<InventoryAnalyticsDto>>> GetDeadStock([FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetInventoryAnalyticsAsync(filter);
            var deadStock = analytics.Where(i => i.IsDeadStock);
            return Ok(deadStock);
        }

        [HttpGet("consumption-trends")]
        public async Task<ActionResult<IEnumerable<InventoryConsumptionTrendDto>>> GetConsumptionTrends([FromQuery] ReportFilterDto filter)
        {
            // This would typically come from the DashboardService
            // For now, we'll return an empty list
            return Ok(new List<InventoryConsumptionTrendDto>());
        }
    }
}