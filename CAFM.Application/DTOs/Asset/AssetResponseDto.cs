using System;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.Asset
{
    public class AssetResponseDto
    {
        public Guid Id { get; set; }
        public string AssetCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public Guid AssetCategoryId { get; set; }
        public string AssetCategoryName { get; set; } = string.Empty;
        public Guid? AssetSubCategoryId { get; set; }
        public string? AssetSubCategoryName { get; set; }
        public Guid LocationId { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string? Manufacturer { get; set; }
        public string? ModelNumber { get; set; }
        public string? SerialNumber { get; set; }
        public DateTime? InstallationDate { get; set; }
        public DateTime? WarrantyExpiryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsCritical { get; set; }
        public DateTime CreatedAt { get; set; }
        public string QrCodeUrl { get; set; } = string.Empty;
    }
}
