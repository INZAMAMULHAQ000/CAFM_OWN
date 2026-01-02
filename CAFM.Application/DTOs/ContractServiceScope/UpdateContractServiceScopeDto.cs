using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.ContractServiceScope
{
    public class UpdateContractServiceScopeDto
    {
        public Guid Id { get; set; }

        [Required]
        public Guid ContractId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
    }
}