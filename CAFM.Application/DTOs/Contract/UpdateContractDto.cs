using System;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.Contract
{
    public class UpdateContractDto
    {
        public Guid Id { get; set; }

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

        public bool IsActive { get; set; }
    }
}