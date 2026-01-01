using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Site;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class SitesController : BaseApiController
    {
        private readonly ISiteService _siteService;

        public SitesController(ISiteService siteService)
        {
            _siteService = siteService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SiteResponseDto>>> GetAll()
        {
            var sites = await _siteService.GetAllAsync();
            return Ok(sites);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SiteResponseDto>> GetById(Guid id)
        {
            var site = await _siteService.GetByIdAsync(id);
            if (site == null) return NotFound();
            return Ok(site);
        }

        [HttpPost]
        public async Task<ActionResult<SiteResponseDto>> Create(CreateSiteDto createDto)
        {
            var site = await _siteService.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = site.Id }, site);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateSiteDto updateDto)
        {
            if (id != updateDto.Id) return BadRequest();
            await _siteService.UpdateAsync(updateDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _siteService.DeleteAsync(id);
            return NoContent();
        }
    }
}
