using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.AssetDocument;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class AssetDocumentsController : BaseApiController
    {
        private readonly IAssetDocumentService _service;

        public AssetDocumentsController(IAssetDocumentService service)
        {
            _service = service;
        }

        [HttpGet("asset/{assetId}")]
        public async Task<ActionResult<IEnumerable<AssetDocumentResponseDto>>> GetByAssetId(Guid assetId)
        {
            var documents = await _service.GetByAssetIdAsync(assetId);
            return Ok(documents);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetDocumentResponseDto>> GetById(Guid id)
        {
            var document = await _service.GetByIdAsync(id);
            if (document == null) return NotFound();
            return Ok(document);
        }

        [HttpPost]
        public async Task<ActionResult<AssetDocumentResponseDto>> Create(CreateAssetDocumentDto createDto)
        {
            var document = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = document.Id }, document);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateAssetDocumentDto updateDto)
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
