using CAFM.Application.DTOs.PredictiveMaintenance;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.PredictiveMaintenance
{
    public class FailureHistoryController : PredictiveMaintenanceBaseController
    {
        private readonly IAssetFailureService _assetFailureService;

        public FailureHistoryController(IAssetFailureService assetFailureService)
        {
            _assetFailureService = assetFailureService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssetFailureDto>>> GetAllFailures()
        {
            var failures = await _assetFailureService.GetAllAsync();
            return Ok(failures);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetFailureDto>> GetFailureById(Guid id)
        {
            var failure = await _assetFailureService.GetByIdAsync(id);
            if (failure == null)
                return NotFound();

            return Ok(failure);
        }

        [HttpGet("asset/{assetId}")]
        public async Task<ActionResult<IEnumerable<AssetFailureDto>>> GetFailuresByAssetId(Guid assetId)
        {
            var failures = await _assetFailureService.GetByAssetIdAsync(assetId);
            return Ok(failures);
        }

        [HttpGet("workorder/{workOrderId}")]
        public async Task<ActionResult<IEnumerable<AssetFailureDto>>> GetFailuresByWorkOrderId(Guid workOrderId)
        {
            var failures = await _assetFailureService.GetByWorkOrderIdAsync(workOrderId);
            return Ok(failures);
        }

        [HttpGet("asset/{assetId}/history")]
        public async Task<ActionResult<IEnumerable<FailureHistoryDto>>> GetFailureHistoryByAssetId(Guid assetId)
        {
            var failureHistory = await _assetFailureService.GetFailureHistoryByAssetIdAsync(assetId);
            return Ok(failureHistory);
        }

        [HttpPost]
        public async Task<ActionResult<AssetFailureDto>> CreateFailure(CreateAssetFailureDto createAssetFailureDto)
        {
            var failure = await _assetFailureService.CreateAsync(createAssetFailureDto);
            return CreatedAtAction(nameof(GetFailureById), new { id = failure.Id }, failure);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<AssetFailureDto>> UpdateFailure(Guid id, UpdateAssetFailureDto updateAssetFailureDto)
        {
            if (id != updateAssetFailureDto.Id)
                return BadRequest();

            var failure = await _assetFailureService.UpdateAsync(updateAssetFailureDto);
            if (failure == null)
                return NotFound();

            return Ok(failure);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFailure(Guid id)
        {
            var result = await _assetFailureService.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}