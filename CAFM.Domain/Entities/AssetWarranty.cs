using System;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public enum WarrantyType
    {
        OEM,
        Extended,
        AMC
    }

    public class AssetWarranty : BaseEntity
    {
        public Guid AssetId { get; set; }

        public WarrantyType WarrantyType { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [MaxLength(100)]
        public string? VendorName { get; set; }

        [MaxLength(200)]
        public string? ContactDetails { get; set; }

        public Asset? Asset { get; set; }
    }
}
