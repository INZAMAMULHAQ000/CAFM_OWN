using CAFM.Application.DTOs.PredictiveMaintenance;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.PredictiveMaintenance
{
    public class AlertsController : PredictiveMaintenanceBaseController
    {
        private readonly IAlertService _alertService;

        public AlertsController(IAlertService alertService)
        {
            _alertService = alertService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlertDto>>> GetAllAlerts()
        {
            var alerts = await _alertService.GetAllAsync();
            return Ok(alerts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AlertDto>> GetAlertById(Guid id)
        {
            var alert = await _alertService.GetByIdAsync(id);
            if (alert == null)
                return NotFound();

            return Ok(alert);
        }

        [HttpGet("asset/{assetId}")]
        public async Task<ActionResult<IEnumerable<AlertDto>>> GetAlertsByAssetId(Guid assetId)
        {
            var alerts = await _alertService.GetByAssetIdAsync(assetId);
            return Ok(alerts);
        }

        [HttpGet("priority/{priority}")]
        public async Task<ActionResult<IEnumerable<AlertDto>>> GetAlertsByPriority(int priority)
        {
            var alerts = await _alertService.GetByPriorityAsync(priority);
            return Ok(alerts);
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<AlertDto>>> GetAlertsByStatus(int status)
        {
            var alerts = await _alertService.GetByStatusAsync(status);
            return Ok(alerts);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<AlertDto>>> GetActiveAlerts()
        {
            var alerts = await _alertService.GetActiveAlertsAsync();
            return Ok(alerts);
        }

        [HttpGet("unresolved")]
        public async Task<ActionResult<IEnumerable<AlertDto>>> GetUnresolvedAlerts()
        {
            var alerts = await _alertService.GetUnresolvedAlertsAsync();
            return Ok(alerts);
        }

        [HttpPost]
        public async Task<ActionResult<AlertDto>> CreateAlert(CreateAlertDto createAlertDto)
        {
            var alert = await _alertService.CreateAsync(createAlertDto);
            return CreatedAtAction(nameof(GetAlertById), new { id = alert.Id }, alert);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AlertDto>> UpdateAlert(Guid id, UpdateAlertDto updateAlertDto)
        {
            if (id != updateAlertDto.Id)
                return BadRequest();

            var alert = await _alertService.UpdateAsync(updateAlertDto);
            if (alert == null)
                return NotFound();

            return Ok(alert);
        }

        [HttpPut("{id}/resolve")]
        public async Task<ActionResult<AlertDto>> ResolveAlert(Guid id, ResolveAlertDto resolveAlertDto)
        {
            if (id != resolveAlertDto.Id)
                return BadRequest();

            var alert = await _alertService.ResolveAsync(resolveAlertDto);
            if (alert == null)
                return NotFound();

            return Ok(alert);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlert(Guid id)
        {
            var result = await _alertService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}