using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public enum AssetStatus
    {
        Active,
        UnderMaintenance,
        Decommissioned
    }

    public class Asset : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string AssetCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public Guid AssetCategoryId { get; set; }
        public Guid? AssetSubCategoryId { get; set; }
        public Guid LocationId { get; set; }

        [MaxLength(100)]
        public string? Manufacturer { get; set; }

        [MaxLength(100)]
        public string? ModelNumber { get; set; }

        [MaxLength(100)]
        public string? SerialNumber { get; set; }

        public DateTime? InstallationDate { get; set; }
        public DateTime? WarrantyExpiryDate { get; set; }

        public AssetStatus Status { get; set; } = AssetStatus.Active;
        public bool IsCritical { get; set; }

        public AssetCategory? AssetCategory { get; set; }
        public AssetSubCategory? AssetSubCategory { get; set; }
        public Location? Location { get; set; }

        public ICollection<AssetWarranty> Warranties { get; set; } = new List<AssetWarranty>();
        public ICollection<AssetDocument> Documents { get; set; } = new List<AssetDocument>();
        public ICollection<ContractAsset> ContractAssets { get; set; } = new List<ContractAsset>();
    }
}
