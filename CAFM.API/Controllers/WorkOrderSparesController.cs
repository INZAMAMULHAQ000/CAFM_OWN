using CAFM.Application.DTOs.WorkOrderSpare;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class WorkOrderSparesController : BaseApiController
    {
        private readonly IWorkOrderSpareService _service;

        public WorkOrderSparesController(IWorkOrderSpareService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkOrderSpareResponseDto>>> GetAll()
        {
            var workOrderSpares = await _service.GetAllAsync();
            return Ok(workOrderSpares);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkOrderSpareResponseDto>> GetById(Guid id)
        {
            var workOrderSpare = await _service.GetByIdAsync(id);
            if (workOrderSpare == null) return NotFound();
            return Ok(workOrderSpare);
        }

        [HttpPost]
        public async Task<ActionResult<WorkOrderSpareResponseDto>> Create(CreateWorkOrderSpareDto createDto)
        {
            var workOrderSpare = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = workOrderSpare.Id }, workOrderSpare);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateWorkOrderSpareDto updateDto)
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

        [HttpGet("workorder/{workOrderId}")]
        public async Task<ActionResult<IEnumerable<WorkOrderSpareResponseDto>>> GetByWorkOrder(Guid workOrderId)
        {
            var workOrderSpares = await _service.GetByWorkOrderAsync(workOrderId);
            return Ok(workOrderSpares);
        }

        [HttpGet("sparepart/{sparePartId}")]
        public async Task<ActionResult<IEnumerable<WorkOrderSpareResponseDto>>> GetBySparePart(Guid sparePartId)
        {
            var workOrderSpares = await _service.GetBySparePartAsync(sparePartId);
            return Ok(workOrderSpares);
        }

        [HttpGet("workorder/{workOrderId}/sparepart/{sparePartId}")]
        public async Task<ActionResult<WorkOrderSpareResponseDto>> GetByWorkOrderAndSparePart(Guid workOrderId, Guid sparePartId)
        {
            var workOrderSpare = await _service.GetByWorkOrderAndSparePartAsync(workOrderId, sparePartId);
            if (workOrderSpare == null) return NotFound();
            return Ok(workOrderSpare);
        }
    }
}