using System;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.Asset
{
    public class UpdateAssetDto
    {
        public Guid Id { get; set; }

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

        public AssetStatus Status { get; set; }
        public bool IsCritical { get; set; }
    }
}
