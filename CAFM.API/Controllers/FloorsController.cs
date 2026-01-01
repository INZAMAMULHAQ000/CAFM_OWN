using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Floor;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class FloorsController : BaseApiController
    {
        private readonly IFloorService _floorService;

        public FloorsController(IFloorService floorService)
        {
            _floorService = floorService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FloorResponseDto>>> GetAll()
        {
            var floors = await _floorService.GetAllAsync();
            return Ok(floors);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FloorResponseDto>> GetById(Guid id)
        {
            var floor = await _floorService.GetByIdAsync(id);
            if (floor == null) return NotFound();
            return Ok(floor);
        }

        [HttpPost]
        public async Task<ActionResult<FloorResponseDto>> Create(CreateFloorDto createDto)
        {
            var floor = await _floorService.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = floor.Id }, floor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateFloorDto updateDto)
        {
            if (id != updateDto.Id) return BadRequest();
            await _floorService.UpdateAsync(updateDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _floorService.DeleteAsync(id);
            return NoContent();
        }
    }
}
