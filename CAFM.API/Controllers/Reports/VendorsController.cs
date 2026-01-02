using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Vendor;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.Reports
{
    [ApiController]
    [Route("api/reports/vendors")]
    public class VendorsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        public VendorsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VendorPerformanceDto>>> GetVendorAnalytics([FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetVendorAnalyticsAsync(filter);
            return Ok(analytics);
        }

        [HttpGet("{vendorId}")]
        public async Task<ActionResult<VendorPerformanceDto>> GetVendorAnalyticsById(Guid vendorId, [FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetVendorAnalyticsByIdAsync(vendorId, filter);
            if (analytics == null) return NotFound();
            return Ok(analytics);
        }

        [HttpGet("sla-compliance")]
        public async Task<ActionResult<IEnumerable<VendorPerformanceDto>>> GetVendorSlaCompliance([FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetVendorAnalyticsAsync(filter);
            return Ok(analytics);
        }

        [HttpGet("response-time")]
        public async Task<ActionResult<IEnumerable<VendorPerformanceDto>>> GetVendorResponseTime([FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetVendorAnalyticsAsync(filter);
            return Ok(analytics);
        }

        [HttpGet("resolution-time")]
        public async Task<ActionResult<IEnumerable<VendorPerformanceDto>>> GetVendorResolutionTime([FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetVendorAnalyticsAsync(filter);
            return Ok(analytics);
        }
    }
}