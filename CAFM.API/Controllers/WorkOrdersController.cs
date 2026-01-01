using CAFM.Application.DTOs.WorkOrder;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class WorkOrdersController : BaseApiController
    {
        private readonly IWorkOrderService _service;

        public WorkOrdersController(IWorkOrderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkOrderResponseDto>>> GetAll()
        {
            var workOrders = await _service.GetAllAsync();
            return Ok(workOrders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkOrderResponseDto>> GetById(Guid id)
        {
            var workOrder = await _service.GetByIdAsync(id);
            if (workOrder == null) return NotFound();
            return Ok(workOrder);
        }

        [HttpPost]
        public async Task<ActionResult<WorkOrderResponseDto>> Create(CreateWorkOrderDto createDto)
        {
            var workOrder = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = workOrder.Id }, workOrder);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateWorkOrderDto updateDto)
        {
            if (id != updateDto.Id) return BadRequest();
            await _service.UpdateAsync(updateDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id}/assign/{technicianId}")]
        public async Task<IActionResult> AssignTechnician(Guid id, Guid technicianId)
        {
            await _service.AssignTechnicianAsync(id, technicianId);
            return NoContent();
        }

        [HttpPost("{id}/status/{statusId}")]
        public async Task<IActionResult> ChangeStatus(Guid id, Guid statusId)
        {
            await _service.ChangeStatusAsync(id, statusId);
            return NoContent();
        }

        [HttpGet("technician/{technicianId}")]
        public async Task<ActionResult<IEnumerable<WorkOrderResponseDto>>> GetByTechnician(Guid technicianId)
        {
            var workOrders = await _service.GetByTechnicianAsync(technicianId);
            return Ok(workOrders);
        }

        [HttpGet("status/{statusId}")]
        public async Task<ActionResult<IEnumerable<WorkOrderResponseDto>>> GetByStatus(Guid statusId)
        {
            var workOrders = await _service.GetByStatusAsync(statusId);
            return Ok(workOrders);
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<WorkOrderResponseDto>>> GetOverdue()
        {
            var workOrders = await _service.GetOverdueWorkOrdersAsync();
            return Ok(workOrders);
        }
    }
}
