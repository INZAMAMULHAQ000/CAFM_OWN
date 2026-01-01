using CAFM.Application.DTOs.WorkOrderTask;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class WorkOrderTasksController : BaseApiController
    {
        private readonly IWorkOrderTaskService _service;

        public WorkOrderTasksController(IWorkOrderTaskService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkOrderTaskResponseDto>> GetById(Guid id)
        {
            var task = await _service.GetByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpGet("workorder/{workOrderId}")]
        public async Task<ActionResult<IEnumerable<WorkOrderTaskResponseDto>>> GetByWorkOrder(Guid workOrderId)
        {
            var tasks = await _service.GetByWorkOrderIdAsync(workOrderId);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<ActionResult<WorkOrderTaskResponseDto>> Create(CreateWorkOrderTaskDto createDto)
        {
            var task = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateWorkOrderTaskDto updateDto)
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
    }
}
