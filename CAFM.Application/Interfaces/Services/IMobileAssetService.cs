using CAFM.Application.DTOs.Asset;
using System;
using System.Threading.Tasks;

namespace CAFM.Application.Interfaces.Services
{
    public interface IMobileAssetService
    {
        Task<MobileAssetResponseDto?> GetAssetByQrCodeAsync(string qrCode, int tenantId);
        Task<bool> CanAccessAssetAsync(Guid assetId, int tenantId);
    }
}