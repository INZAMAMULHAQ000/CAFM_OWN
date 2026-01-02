using CAFM.Application.DTOs.InventoryTransaction;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers
{
    public class InventoryTransactionsController : BaseApiController
    {
        private readonly IInventoryTransactionService _service;

        public InventoryTransactionsController(IInventoryTransactionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryTransactionResponseDto>>> GetAll()
        {
            var transactions = await _service.GetAllAsync();
            return Ok(transactions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InventoryTransactionResponseDto>> GetById(Guid id)
        {
            var transaction = await _service.GetByIdAsync(id);
            if (transaction == null) return NotFound();
            return Ok(transaction);
        }

        [HttpPost]
        public async Task<ActionResult<InventoryTransactionResponseDto>> Create(CreateInventoryTransactionDto createDto)
        {
            var transaction = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateInventoryTransactionDto updateDto)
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

        [HttpGet("sparepart/{sparePartId}")]
        public async Task<ActionResult<IEnumerable<InventoryTransactionResponseDto>>> GetTransactionsBySparePart(Guid sparePartId)
        {
            var transactions = await _service.GetTransactionsBySparePartAsync(sparePartId);
            return Ok(transactions);
        }

        [HttpGet("workorder/{workOrderId}")]
        public async Task<ActionResult<IEnumerable<InventoryTransactionResponseDto>>> GetTransactionsByWorkOrder(Guid workOrderId)
        {
            var transactions = await _service.GetTransactionsByWorkOrderAsync(workOrderId);
            return Ok(transactions);
        }

        [HttpGet("location/{locationId}")]
        public async Task<ActionResult<IEnumerable<InventoryTransactionResponseDto>>> GetTransactionsByLocation(Guid locationId)
        {
            var transactions = await _service.GetTransactionsByLocationAsync(locationId);
            return Ok(transactions);
        }

        [HttpGet("date-range")]
        public async Task<ActionResult<IEnumerable<InventoryTransactionResponseDto>>> GetTransactionsByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var transactions = await _service.GetTransactionsByDateRangeAsync(startDate, endDate);
            return Ok(transactions);
        }
    }
}