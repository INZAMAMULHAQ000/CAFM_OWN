using CAFM.Application.DTOs;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.Reports
{
    [ApiController]
    [Route("api/reports/assets")]
    public class AssetsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        public AssetsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssetAnalyticsDto>>> GetAssetAnalytics([FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetAssetAnalyticsAsync(filter);
            return Ok(analytics);
        }

        [HttpGet("{assetId}")]
        public async Task<ActionResult<AssetAnalyticsDto>> GetAssetAnalyticsById(Guid assetId, [FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetAssetAnalyticsByIdAsync(assetId, filter);
            if (analytics == null) return NotFound();
            return Ok(analytics);
        }

        [HttpGet("downtime-ranking")]
        public async Task<ActionResult<IEnumerable<AssetDowntimeRankingDto>>> GetAssetDowntimeRanking([FromQuery] ReportFilterDto filter)
        {
            var ranking = await _analyticsService.GetAssetAnalyticsAsync(filter);
            // Convert AssetAnalyticsDto to AssetDowntimeRankingDto
            var downtimeRanking = new List<AssetDowntimeRankingDto>();
            foreach (var item in ranking)
            {
                downtimeRanking.Add(new AssetDowntimeRankingDto
                {
                    AssetId = item.AssetId,
                    AssetName = item.AssetName,
                    DowntimeHours = item.DowntimeHours,
                    TotalBreakdowns = item.TotalBreakdowns,
                    AvgDowntimePerBreakdownHours = item.DowntimeHours > 0 ? (double)item.DowntimeHours / item.TotalBreakdowns : 0
                });
            }
            return Ok(downtimeRanking);
        }

        [HttpGet("mtbf")]
        public async Task<ActionResult<IEnumerable<AssetAnalyticsDto>>> GetAssetMtbf([FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetAssetAnalyticsAsync(filter);
            return Ok(analytics);
        }

        [HttpGet("mttr")]
        public async Task<ActionResult<IEnumerable<AssetAnalyticsDto>>> GetAssetMttr([FromQuery] ReportFilterDto filter)
        {
            var analytics = await _analyticsService.GetAssetAnalyticsAsync(filter);
            return Ok(analytics);
        }
    }
}