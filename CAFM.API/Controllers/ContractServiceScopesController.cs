using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.ContractServiceScope;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class ContractServiceScopesController : BaseApiController
    {
        private readonly IContractServiceScopeService _service;

        public ContractServiceScopesController(IContractServiceScopeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContractServiceScopeResponseDto>>> GetAll()
        {
            var contractServiceScopes = await _service.GetAllAsync();
            return Ok(contractServiceScopes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ContractServiceScopeResponseDto>> GetById(Guid id)
        {
            var contractServiceScope = await _service.GetByIdAsync(id);
            if (contractServiceScope == null) return NotFound();
            return Ok(contractServiceScope);
        }

        [HttpPost]
        public async Task<ActionResult<ContractServiceScopeResponseDto>> Create(CreateContractServiceScopeDto createDto)
        {
            try
            {
                var contractServiceScope = await _service.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = contractServiceScope.Id }, contractServiceScope);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateContractServiceScopeDto updateDto)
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

        [HttpGet("contract/{contractId}")]
        public async Task<ActionResult<IEnumerable<ContractServiceScopeResponseDto>>> GetByContractId(Guid contractId)
        {
            var contractServiceScopes = await _service.GetByContractIdAsync(contractId);
            return Ok(contractServiceScopes);
        }
    }
}