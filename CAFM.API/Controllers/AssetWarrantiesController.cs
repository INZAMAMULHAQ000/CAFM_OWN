using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.AssetWarranty;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class AssetWarrantiesController : BaseApiController
    {
        private readonly IAssetWarrantyService _service;

        public AssetWarrantiesController(IAssetWarrantyService service)
        {
            _service = service;
        }

        [HttpGet("asset/{assetId}")]
        public async Task<ActionResult<IEnumerable<AssetWarrantyResponseDto>>> GetByAssetId(Guid assetId)
        {
            var warranties = await _service.GetByAssetIdAsync(assetId);
            return Ok(warranties);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetWarrantyResponseDto>> GetById(Guid id)
        {
            var warranty = await _service.GetByIdAsync(id);
            if (warranty == null) return NotFound();
            return Ok(warranty);
        }

        [HttpPost]
        public async Task<ActionResult<AssetWarrantyResponseDto>> Create(CreateAssetWarrantyDto createDto)
        {
            var warranty = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = warranty.Id }, warranty);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateAssetWarrantyDto updateDto)
        {
            if (id != updateDto.Id) return BadRequest();
            await _service.UpdateAsync(updateDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
