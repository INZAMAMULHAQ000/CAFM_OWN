using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.ContractAsset;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class ContractAssetsController : BaseApiController
    {
        private readonly IContractAssetService _service;

        public ContractAssetsController(IContractAssetService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContractAssetResponseDto>>> GetAll()
        {
            var contractAssets = await _service.GetAllAsync();
            return Ok(contractAssets);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ContractAssetResponseDto>> GetById(Guid id)
        {
            var contractAsset = await _service.GetByIdAsync(id);
            if (contractAsset == null) return NotFound();
            return Ok(contractAsset);
        }

        [HttpPost]
        public async Task<ActionResult<ContractAssetResponseDto>> Create(CreateContractAssetDto createDto)
        {
            try
            {
                var contractAsset = await _service.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = contractAsset.Id }, contractAsset);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateContractAssetDto updateDto)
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
        public async Task<ActionResult<IEnumerable<ContractAssetResponseDto>>> GetByContractId(Guid contractId)
        {
            var contractAssets = await _service.GetByContractIdAsync(contractId);
            return Ok(contractAssets);
        }

        [HttpGet("asset/{assetId}")]
        public async Task<ActionResult<IEnumerable<ContractAssetResponseDto>>> GetByAssetId(Guid assetId)
        {
            var contractAssets = await _service.GetByAssetIdAsync(assetId);
            return Ok(contractAssets);
        }

        [HttpGet("asset/{assetId}/active")]
        public async Task<ActionResult<IEnumerable<ContractAssetResponseDto>>> GetActiveContractAssetsByAssetId(Guid assetId)
        {
            var contractAssets = await _service.GetActiveContractAssetsByAssetIdAsync(assetId);
            return Ok(contractAssets);
        }
    }
}