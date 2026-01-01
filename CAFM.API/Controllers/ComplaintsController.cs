using CAFM.Application.DTOs.Complaint;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class ComplaintsController : BaseApiController
    {
        private readonly IComplaintService _service;

        public ComplaintsController(IComplaintService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ComplaintResponseDto>>> GetAll()
        {
            var items = await _service.GetAllComplaintsAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ComplaintResponseDto>> GetById(Guid id)
        {
            var item = await _service.GetComplaintByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<ComplaintResponseDto>> Create(CreateComplaintDto createDto)
        {
            var created = await _service.CreateComplaintAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [AllowAnonymous]
        [HttpPost("public")]
        public async Task<ActionResult<ComplaintResponseDto>> CreatePublic(CreateComplaintDto createDto)
        {
            var created = await _service.CreateComplaintAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateComplaintDto updateDto)
        {
            if (id != updateDto.Id) return BadRequest();
            await _service.UpdateComplaintAsync(updateDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteComplaintAsync(id);
            return NoContent();
        }

        [HttpPost("{id}/workorder")]
        public async Task<ActionResult<Guid>> CreateWorkOrder(Guid id, [FromQuery] Guid createdByUserId)
        {
            var workOrderId = await _service.CreateWorkOrderFromComplaintAsync(id, createdByUserId);
            return Ok(workOrderId);
        }

        [HttpGet("location/{locationId}")]
        public async Task<ActionResult<IEnumerable<ComplaintResponseDto>>> GetByLocation(Guid locationId)
        {
            var items = await _service.GetComplaintsByLocationAsync(locationId);
            return Ok(items);
        }

        [HttpGet("status/{statusId}")]
        public async Task<ActionResult<IEnumerable<ComplaintResponseDto>>> GetByStatus(Guid statusId)
        {
            var items = await _service.GetComplaintsByStatusAsync(statusId);
            return Ok(items);
        }

        [HttpGet("without-workorder")]
        public async Task<ActionResult<IEnumerable<ComplaintResponseDto>>> GetWithoutWorkOrder()
        {
            var items = await _service.GetComplaintsWithoutWorkOrderAsync();
            return Ok(items);
        }

        [HttpGet("with-workorder")]
        public async Task<ActionResult<IEnumerable<ComplaintResponseDto>>> GetWithWorkOrder()
        {
            var items = await _service.GetComplaintsWithWorkOrderAsync();
            return Ok(items);
        }
    }
}
