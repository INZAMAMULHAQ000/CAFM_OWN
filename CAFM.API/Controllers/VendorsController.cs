using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Vendor;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class VendorsController : BaseApiController
    {
        private readonly IVendorService _service;

        public VendorsController(IVendorService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VendorResponseDto>>> GetAll()
        {
            var vendors = await _service.GetAllAsync();
            return Ok(vendors);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VendorResponseDto>> GetById(Guid id)
        {
            var vendor = await _service.GetByIdAsync(id);
            if (vendor == null) return NotFound();
            return Ok(vendor);
        }

        [HttpPost]
        public async Task<ActionResult<VendorResponseDto>> Create(CreateVendorDto createDto)
        {
            try
            {
                var vendor = await _service.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = vendor.Id }, vendor);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateVendorDto updateDto)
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

        [HttpGet("code/{vendorCode}")]
        public async Task<ActionResult<VendorResponseDto>> GetByVendorCode(string vendorCode)
        {
            var vendor = await _service.GetByVendorCodeAsync(vendorCode);
            if (vendor == null) return NotFound();
            return Ok(vendor);
        }
    }
}