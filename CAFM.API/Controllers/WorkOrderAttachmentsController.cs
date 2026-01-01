using CAFM.Application.DTOs.WorkOrderAttachment;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class WorkOrderAttachmentsController : BaseApiController
    {
        private readonly IWorkOrderAttachmentService _service;

        public WorkOrderAttachmentsController(IWorkOrderAttachmentService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkOrderAttachmentResponseDto>> GetById(Guid id)
        {
            var attachment = await _service.GetByIdAsync(id);
            if (attachment == null) return NotFound();
            return Ok(attachment);
        }

        [HttpGet("workorder/{workOrderId}")]
        public async Task<ActionResult<IEnumerable<WorkOrderAttachmentResponseDto>>> GetByWorkOrder(Guid workOrderId)
        {
            var attachments = await _service.GetByWorkOrderIdAsync(workOrderId);
            return Ok(attachments);
        }

        [HttpPost]
        public async Task<ActionResult<WorkOrderAttachmentResponseDto>> Create(CreateWorkOrderAttachmentDto createDto)
        {
            var attachment = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = attachment.Id }, attachment);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
