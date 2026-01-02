using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.ContractAsset
{
    public class CreateContractAssetDto
    {
        [Required]
        public Guid ContractId { get; set; }

        [Required]
        public Guid AssetId { get; set; }
    }
}