using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public enum ContractType
    {
        AMC,
        Warranty,
        Service
    }

    public class Contract : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        [Required]
        [MaxLength(50)]
        public string ContractNumber { get; set; } = string.Empty;

        [Required]
        public Guid VendorId { get; set; }

        [Required]
        public ContractType ContractType { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [MaxLength(1000)]
        public string? CoverageDetails { get; set; }

        public decimal ContractValue { get; set; }

        public bool IsActive { get; set; } = true;

        public Vendor? Vendor { get; set; }
        public ICollection<ContractAsset> ContractAssets { get; set; } = new List<ContractAsset>();
        public ICollection<ContractServiceScope> ContractServiceScopes { get; set; } = new List<ContractServiceScope>();
        public ICollection<ContractDocument> ContractDocuments { get; set; } = new List<ContractDocument>();
    }
}