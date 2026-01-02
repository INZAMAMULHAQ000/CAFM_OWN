using System;

namespace CAFM.Application.DTOs.ContractAsset
{
    public class ContractAssetResponseDto
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public string ContractNumber { get; set; } = string.Empty;
        public Guid AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}