using CAFM.API.Extensions;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace CAFM.API.Controllers.Mobile
{
    [ApiController]
    [Route("api/mobile/assets")]
    [Authorize(Policy = "Technician")]
    public class MobileAssetsController : BaseApiController
    {
        private readonly IMobileAssetService _mobileAssetService;

        public MobileAssetsController(IMobileAssetService mobileAssetService)
        {
            _mobileAssetService = mobileAssetService;
        }

        [HttpGet("scan/{qrCode}")]
        public async Task<ActionResult<MobileAssetResponseDto>> ScanAsset(string qrCode)
        {
            var tenantId = User.GetTenantId();
            if (tenantId == null)
            {
                return Unauthorized();
            }

            var asset = await _mobileAssetService.GetAssetByQrCodeAsync(qrCode, tenantId.Value);
            if (asset == null)
            {
                return NotFound();
            }

            return Ok(asset);
        }
    }
}