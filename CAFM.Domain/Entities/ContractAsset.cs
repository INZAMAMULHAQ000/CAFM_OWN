using System;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class ContractAsset : BaseEntity
    {
        [Required]
        public Guid ContractId { get; set; }

        [Required]
        public Guid AssetId { get; set; }

        public Contract? Contract { get; set; }
        public Asset? Asset { get; set; }
    }
}