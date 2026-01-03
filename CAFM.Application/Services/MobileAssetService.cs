using AutoMapper;
using CAFM.Application.DTOs.Asset;
using CAFM.Application.Interfaces.Repositories;
using CAFM.Application.Interfaces.Services;
using System;
using System.Threading.Tasks;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class MobileAssetService : IMobileAssetService
    {
        private readonly IAssetRepository _assetRepository;
        private readonly IMapper _mapper;

        public MobileAssetService(IAssetRepository assetRepository, IMapper mapper)
        {
            _assetRepository = assetRepository;
            _mapper = mapper;
        }

        public async Task<MobileAssetResponseDto?> GetAssetByQrCodeAsync(string qrCode, int tenantId)
        {
            // In a real implementation, the QR code would likely be stored in the asset
            // For now, we'll assume the QR code is the asset code
            var asset = await _assetRepository.GetByAssetCodeAsync(qrCode, tenantId);
            
            if (asset == null)
            {
                return null;
            }

            // Map to mobile DTO
            var mobileDto = _mapper.Map<MobileAssetResponseDto>(asset);
            return mobileDto;
        }

        public async Task<bool> CanAccessAssetAsync(Guid assetId, int tenantId)
        {
            var asset = await _assetRepository.GetByIdAsync(assetId);
            return asset != null && asset.TenantId == tenantId;
        }
    }
}