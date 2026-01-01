using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Building;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class BuildingsController : BaseApiController
    {
        private readonly IBuildingService _buildingService;

        public BuildingsController(IBuildingService buildingService)
        {
            _buildingService = buildingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BuildingResponseDto>>> GetAll()
        {
            var buildings = await _buildingService.GetAllAsync();
            return Ok(buildings);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BuildingResponseDto>> GetById(Guid id)
        {
            var building = await _buildingService.GetByIdAsync(id);
            if (building == null) return NotFound();
            return Ok(building);
        }

        [HttpPost]
        public async Task<ActionResult<BuildingResponseDto>> Create(CreateBuildingDto createDto)
        {
            var building = await _buildingService.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = building.Id }, building);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateBuildingDto updateDto)
        {
            if (id != updateDto.Id) return BadRequest();
            await _buildingService.UpdateAsync(updateDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _buildingService.DeleteAsync(id);
            return NoContent();
        }
    }
}
