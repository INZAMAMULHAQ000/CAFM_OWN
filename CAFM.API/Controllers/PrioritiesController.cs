using CAFM.Application.DTOs.Priority;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class PrioritiesController : BaseApiController
    {
        private readonly IPriorityService _service;

        public PrioritiesController(IPriorityService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PriorityResponseDto>>> GetAll()
        {
            var priorities = await _service.GetAllAsync();
            return Ok(priorities);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PriorityResponseDto>> GetById(Guid id)
        {
            var priority = await _service.GetByIdAsync(id);
            if (priority == null) return NotFound();
            return Ok(priority);
        }

        [HttpPost]
        public async Task<ActionResult<PriorityResponseDto>> Create(CreatePriorityDto createDto)
        {
            var priority = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = priority.Id }, priority);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdatePriorityDto updateDto)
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
