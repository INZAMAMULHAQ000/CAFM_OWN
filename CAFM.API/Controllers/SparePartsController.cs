using CAFM.Application.DTOs.SparePart;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class SparePartsController : BaseApiController
    {
        private readonly ISparePartService _service;

        public SparePartsController(ISparePartService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SparePartResponseDto>>> GetAll()
        {
            var spareParts = await _service.GetAllAsync();
            return Ok(spareParts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SparePartResponseDto>> GetById(Guid id)
        {
            var sparePart = await _service.GetByIdAsync(id);
            if (sparePart == null) return NotFound();
            return Ok(sparePart);
        }

        [HttpPost]
        public async Task<ActionResult<SparePartResponseDto>> Create(CreateSparePartDto createDto)
        {
            var sparePart = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = sparePart.Id }, sparePart);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateSparePartDto updateDto)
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

        [HttpGet("code/{partCode}")]
        public async Task<ActionResult<SparePartResponseDto>> GetByPartCode(string partCode)
        {
            var sparePart = await _service.GetByPartCodeAsync(partCode);
            if (sparePart == null) return NotFound();
            return Ok(sparePart);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<SparePartResponseDto>>> GetActiveSpareParts()
        {
            var spareParts = await _service.GetActiveSparePartsAsync();
            return Ok(spareParts);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<SparePartResponseDto>>> GetSparePartsByCategory(Guid categoryId)
        {
            var spareParts = await _service.GetSparePartsByCategoryAsync(categoryId);
            return Ok(spareParts);
        }
    }
}