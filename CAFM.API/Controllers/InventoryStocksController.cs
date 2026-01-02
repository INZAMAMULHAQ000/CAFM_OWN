using CAFM.Application.DTOs.InventoryStock;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class InventoryStocksController : BaseApiController
    {
        private readonly IInventoryStockService _service;

        public InventoryStocksController(IInventoryStockService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryStockResponseDto>>> GetAll()
        {
            var stocks = await _service.GetAllAsync();
            return Ok(stocks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InventoryStockResponseDto>> GetById(Guid id)
        {
            var stock = await _service.GetByIdAsync(id);
            if (stock == null) return NotFound();
            return Ok(stock);
        }

        [HttpPost]
        public async Task<ActionResult<InventoryStockResponseDto>> Create(CreateInventoryStockDto createDto)
        {
            var stock = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = stock.Id }, stock);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateInventoryStockDto updateDto)
        {
            if (id != updateDto.Id) return BadRequest();
            await _service.UpdateAsync(updateDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("sparepart/{sparePartId}/location/{locationId}")]
        public async Task<ActionResult<InventoryStockResponseDto>> GetBySparePartAndLocation(Guid sparePartId, Guid locationId)
        {
            var stock = await _service.GetBySparePartAndLocationAsync(sparePartId, locationId);
            if (stock == null) return NotFound();
            return Ok(stock);
        }

        [HttpGet("location/{locationId}")]
        public async Task<ActionResult<IEnumerable<InventoryStockResponseDto>>> GetStockByLocation(Guid locationId)
        {
            var stocks = await _service.GetStockByLocationAsync(locationId);
            return Ok(stocks);
        }

        [HttpGet("low-stock")]
        public async Task<ActionResult<IEnumerable<InventoryStockResponseDto>>> GetLowStockItems()
        {
            var stocks = await _service.GetLowStockItemsAsync();
            return Ok(stocks);
        }

        [HttpGet("sparepart/{sparePartId}")]
        public async Task<ActionResult<IEnumerable<InventoryStockResponseDto>>> GetStockBySparePart(Guid sparePartId)
        {
            var stocks = await _service.GetStockBySparePartAsync(sparePartId);
            return Ok(stocks);
        }

        [HttpPut("update-stock/{sparePartId}/location/{locationId}")]
        public async Task<ActionResult<InventoryStockResponseDto>> UpdateStock(Guid sparePartId, Guid locationId, [FromQuery] int quantityChange, [FromQuery] string? remarks = null)
        {
            var stock = await _service.UpdateStockAsync(sparePartId, locationId, quantityChange, remarks);
            return Ok(stock);
        }
    }
}