using CAFM.Application.DTOs.PredictiveMaintenance;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.PredictiveMaintenance
{
    public class AssetsController : PredictiveMaintenanceBaseController
    {
        private readonly IPredictiveMaintenanceService _predictiveMaintenanceService;

        public AssetsController(IPredictiveMaintenanceService predictiveMaintenanceService)
        {
            _predictiveMaintenanceService = predictiveMaintenanceService;
        }

        [HttpGet("high-risk")]
        public async Task<ActionResult<IEnumerable<HighRiskAssetDto>>> GetHighRiskAssets([FromQuery] int minRiskScore = 70)
        {
            var highRiskAssets = await _predictiveMaintenanceService.GetHighRiskAssetsAsync(minRiskScore);
            return Ok(highRiskAssets);
        }

        [HttpGet("{assetId}/mttf")]
        public async Task<ActionResult<double>> GetMTTF(Guid assetId)
        {
            var mttf = await _predictiveMaintenanceService.GetMTTFAverageAsync(assetId);
            return Ok(mttf);
        }

        [HttpGet("{assetId}/mttr")]
        public async Task<ActionResult<double>> GetMTTR(Guid assetId)
        {
            var mttr = await _predictiveMaintenanceService.GetMTTRAverageAsync(assetId);
            return Ok(mttr);
        }

        [HttpGet("{assetId}/failure-count")]
        public async Task<ActionResult<int>> GetFailureCount(Guid assetId, [FromQuery] int days = 30)
        {
            var failureCount = await _predictiveMaintenanceService.GetFailureCountAsync(assetId, days);
            return Ok(failureCount);
        }
    }
}