using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class AssetsController : BaseApiController
    {
        private readonly IAssetService _service;

        public AssetsController(IAssetService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssetResponseDto>>> GetAll()
        {
            var assets = await _service.GetAllAsync();
            return Ok(assets);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetResponseDto>> GetById(Guid id)
        {
            var asset = await _service.GetByIdAsync(id);
            if (asset == null) return NotFound();
            return Ok(asset);
        }

        [HttpPost]
        public async Task<ActionResult<AssetResponseDto>> Create(CreateAssetDto createDto)
        {
            try
            {
                var asset = await _service.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = asset.Id }, asset);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateAssetDto updateDto)
        {
            if (id != updateDto.Id) return BadRequest();
            try
            {
                await _service.UpdateAsync(updateDto);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("location/{locationId}")]
        public async Task<ActionResult<IEnumerable<AssetResponseDto>>> GetByLocation(Guid locationId)
        {
            var assets = await _service.GetAssetsByLocationAsync(locationId);
            return Ok(assets);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<AssetResponseDto>>> GetByCategory(Guid categoryId)
        {
            var assets = await _service.GetAssetsByCategoryAsync(categoryId);
            return Ok(assets);
        }
    }
}
