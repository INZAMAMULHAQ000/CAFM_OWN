using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Location;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class LocationsController : BaseApiController
    {
        private readonly ILocationService _locationService;

        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LocationResponseDto>>> GetAll()
        {
            var locations = await _locationService.GetAllAsync();
            return Ok(locations);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LocationResponseDto>> GetById(Guid id)
        {
            var location = await _locationService.GetByIdAsync(id);
            if (location == null) return NotFound();
            return Ok(location);
        }

        [HttpPost]
        public async Task<ActionResult<LocationResponseDto>> Create(CreateLocationDto createDto)
        {
            var location = await _locationService.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = location.Id }, location);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateLocationDto updateDto)
        {
            if (id != updateDto.Id) return BadRequest();
            await _locationService.UpdateAsync(updateDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _locationService.DeleteAsync(id);
            return NoContent();
        }
    }
}
