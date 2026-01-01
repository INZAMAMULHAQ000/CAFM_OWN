using CAFM.Application.DTOs.Ppm;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class PpmChecklistItemController : BaseApiController
    {
        private readonly IPpmChecklistItemService _service;

        public PpmChecklistItemController(IPpmChecklistItemService service)
        {
            _service = service;
        }

        [HttpPost("plan/{ppmPlanId}")]
        public async Task<IActionResult> Add(Guid ppmPlanId, CreatePpmChecklistItemDto dto)
        {
            var item = await _service.AddAsync(ppmPlanId, dto);
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdatePpmChecklistItemDto dto)
        {
            if (id != dto.Id) return BadRequest();
            await _service.UpdateAsync(dto);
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
