using System;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class ContractServiceScope : BaseEntity
    {
        [Required]
        public Guid ContractId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public Contract? Contract { get; set; }
    }
}