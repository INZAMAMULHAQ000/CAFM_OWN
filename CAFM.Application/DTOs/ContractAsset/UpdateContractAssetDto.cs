using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.ContractAsset
{
    public class UpdateContractAssetDto
    {
        public Guid Id { get; set; }

        [Required]
        public Guid ContractId { get; set; }

        [Required]
        public Guid AssetId { get; set; }
    }
}