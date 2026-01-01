using CAFM.Application.DTOs.Ppm;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class PpmController : BaseApiController
    {
        private readonly IPpmService _ppmService;

        public PpmController(IPpmService ppmService)
        {
            _ppmService = ppmService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var plans = await _ppmService.GetAllActivePlansAsync();
            return Ok(plans);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var plan = await _ppmService.GetPlanByIdAsync(id);
            if (plan == null) return NotFound();
            return Ok(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePpmPlanDto dto)
        {
            var plan = await _ppmService.CreatePlanAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = plan.Id }, plan);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdatePpmPlanDto dto)
        {
            if (id != dto.Id) return BadRequest();
            await _ppmService.UpdatePlanAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _ppmService.DeletePlanAsync(id);
            return NoContent();
        }

        [HttpPost("{id}/generate-schedules")]
        public async Task<IActionResult> GenerateSchedules(Guid id)
        {
            await _ppmService.GenerateSchedulesAsync(id);
            return NoContent();
        }

        [HttpPost("schedules/{scheduleId}/trigger-workorder")]
        public async Task<IActionResult> TriggerWorkOrder(Guid scheduleId)
        {
            try
            {
                await _ppmService.TriggerWorkOrderAsync(scheduleId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("upcoming-schedules")]
        public async Task<IActionResult> GetUpcomingSchedules([FromQuery] int days = 7)
        {
            var schedules = await _ppmService.GetUpcomingSchedulesAsync(days);
            return Ok(schedules);
        }
        
        [HttpPost("process-due-schedules")]
        public async Task<IActionResult> ProcessDueSchedules()
        {
             await _ppmService.ProcessDueSchedulesAsync();
             return Ok("Due schedules processed.");
        }

        [HttpGet("compliance-report")]
        public async Task<IActionResult> GetComplianceReport()
        {
            var report = await _ppmService.GetComplianceReportAsync();
            return Ok(report);
        }
    }
}
