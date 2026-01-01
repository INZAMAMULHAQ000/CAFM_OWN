using CAFM.Application.DTOs.ComplaintAttachment;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class ComplaintAttachmentsController : BaseApiController
    {
        private readonly IComplaintAttachmentService _service;

        public ComplaintAttachmentsController(IComplaintAttachmentService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<ComplaintAttachmentResponseDto>> Create(CreateComplaintAttachmentDto createDto)
        {
            var created = await _service.AddAttachmentAsync(createDto);
            return CreatedAtAction(nameof(GetByComplaint), new { complaintId = created.ComplaintId }, created);
        }

        [HttpGet("complaint/{complaintId}")]
        public async Task<ActionResult<IEnumerable<ComplaintAttachmentResponseDto>>> GetByComplaint(Guid complaintId)
        {
            var items = await _service.GetAttachmentsByComplaintIdAsync(complaintId);
            return Ok(items);
        }
    }
}
