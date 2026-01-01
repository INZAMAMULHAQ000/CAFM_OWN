using CAFM.Application.DTOs.WorkOrderComment;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class WorkOrderCommentsController : BaseApiController
    {
        private readonly IWorkOrderCommentService _service;

        public WorkOrderCommentsController(IWorkOrderCommentService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkOrderCommentResponseDto>> GetById(Guid id)
        {
            var comment = await _service.GetByIdAsync(id);
            if (comment == null) return NotFound();
            return Ok(comment);
        }

        [HttpGet("workorder/{workOrderId}")]
        public async Task<ActionResult<IEnumerable<WorkOrderCommentResponseDto>>> GetByWorkOrder(Guid workOrderId)
        {
            var comments = await _service.GetByWorkOrderIdAsync(workOrderId);
            return Ok(comments);
        }

        [HttpPost]
        public async Task<ActionResult<WorkOrderCommentResponseDto>> Create(CreateWorkOrderCommentDto createDto)
        {
            var comment = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = comment.Id }, comment);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
