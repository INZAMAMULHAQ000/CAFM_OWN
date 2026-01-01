using CAFM.Application.DTOs.ComplaintComment;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class ComplaintCommentsController : BaseApiController
    {
        private readonly IComplaintCommentService _service;

        public ComplaintCommentsController(IComplaintCommentService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<ActionResult<ComplaintCommentResponseDto>> Create(CreateComplaintCommentDto createDto)
        {
            var created = await _service.AddCommentAsync(createDto);
            return CreatedAtAction(nameof(GetByComplaint), new { complaintId = created.ComplaintId }, created);
        }

        [HttpGet("complaint/{complaintId}")]
        public async Task<ActionResult<IEnumerable<ComplaintCommentResponseDto>>> GetByComplaint(Guid complaintId)
        {
            var items = await _service.GetCommentsByComplaintIdAsync(complaintId);
            return Ok(items);
        }
    }
}
