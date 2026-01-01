using System;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.AssetWarranty
{
    public class AssetWarrantyResponseDto
    {
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }
        public string WarrantyType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? VendorName { get; set; }
        public string? ContactDetails { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
