using System;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.AssetWarranty
{
    public class UpdateAssetWarrantyDto
    {
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }

        public WarrantyType WarrantyType { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [MaxLength(100)]
        public string? VendorName { get; set; }

        [MaxLength(200)]
        public string? ContactDetails { get; set; }
    }
}
