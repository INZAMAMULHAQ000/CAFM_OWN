using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.DTOs.Contract;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class ContractsController : BaseApiController
    {
        private readonly IContractService _service;

        public ContractsController(IContractService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContractResponseDto>>> GetAll()
        {
            var contracts = await _service.GetAllAsync();
            return Ok(contracts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ContractResponseDto>> GetById(Guid id)
        {
            var contract = await _service.GetByIdAsync(id);
            if (contract == null) return NotFound();
            return Ok(contract);
        }

        [HttpPost]
        public async Task<ActionResult<ContractResponseDto>> Create(CreateContractDto createDto)
        {
            try
            {
                var contract = await _service.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = contract.Id }, contract);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateContractDto updateDto)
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

        [HttpGet("vendor/{vendorId}")]
        public async Task<ActionResult<IEnumerable<ContractResponseDto>>> GetByVendorId(Guid vendorId)
        {
            var contracts = await _service.GetByVendorIdAsync(vendorId);
            return Ok(contracts);
        }

        [HttpGet("asset/{assetId}")]
        public async Task<ActionResult<IEnumerable<ContractResponseDto>>> GetByAssetId(Guid assetId)
        {
            var contracts = await _service.GetByAssetIdAsync(assetId);
            return Ok(contracts);
        }

        [HttpGet("expiring/{days}")]
        public async Task<ActionResult<IEnumerable<ContractResponseDto>>> GetExpiringContracts(int days)
        {
            var contracts = await _service.GetExpiringContractsAsync(days);
            return Ok(contracts);
        }

        [HttpGet("number/{contractNumber}")]
        public async Task<ActionResult<ContractResponseDto>> GetByContractNumber(string contractNumber)
        {
            var contract = await _service.GetByContractNumberAsync(contractNumber);
            if (contract == null) return NotFound();
            return Ok(contract);
        }

        [HttpGet("{contractId}/assets")]
        public async Task<ActionResult<IEnumerable<AssetResponseDto>>> GetAssetsUnderContract(Guid contractId)
        {
            var assets = await _service.GetAssetsUnderContractAsync(contractId);
            return Ok(assets);
        }
    }
}