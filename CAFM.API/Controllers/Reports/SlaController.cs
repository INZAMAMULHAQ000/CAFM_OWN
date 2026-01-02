using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Sla;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.Reports
{
    [ApiController]
    [Route("api/reports/sla")]
    public class SlaController : ControllerBase
    {
        private readonly ISlaService _slaService;

        public SlaController(ISlaService slaService)
        {
            _slaService = slaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SlaReportDto>>> GetSlaReport([FromQuery] ReportFilterDto filter)
        {
            var report = await _slaService.GetSlaReportAsync(filter);
            return Ok(report);
        }

        [HttpGet("compliance")]
        public async Task<ActionResult<double>> GetSlaCompliancePercentage([FromQuery] ReportFilterDto filter)
        {
            var compliance = await _slaService.GetSlaCompliancePercentageAsync(filter);
            return Ok(compliance);
        }

        [HttpGet("{workOrderId}")]
        public async Task<ActionResult<SlaReportDto>> GetSlaForWorkOrder(Guid workOrderId)
        {
            var report = await _slaService.GetSlaForWorkOrderAsync(workOrderId);
            if (report == null) return NotFound();
            return Ok(report);
        }

        [HttpGet("breached")]
        public async Task<ActionResult<IEnumerable<SlaReportDto>>> GetBreachedSlaReport([FromQuery] ReportFilterDto filter)
        {
            var report = await _slaService.GetBreachedSlaReportAsync(filter);
            return Ok(report);
        }
    }
}