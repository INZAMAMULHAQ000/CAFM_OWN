using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.AssetSubCategory;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class AssetSubCategoriesController : BaseApiController
    {
        private readonly IAssetSubCategoryService _service;

        public AssetSubCategoriesController(IAssetSubCategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssetSubCategoryResponseDto>>> GetAll()
        {
            var subCategories = await _service.GetAllAsync();
            return Ok(subCategories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetSubCategoryResponseDto>> GetById(Guid id)
        {
            var subCategory = await _service.GetByIdAsync(id);
            if (subCategory == null) return NotFound();
            return Ok(subCategory);
        }

        [HttpPost]
        public async Task<ActionResult<AssetSubCategoryResponseDto>> Create(CreateAssetSubCategoryDto createDto)
        {
            var subCategory = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = subCategory.Id }, subCategory);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateAssetSubCategoryDto updateDto)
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
