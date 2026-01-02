using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.ContractDocument
{
    public class CreateContractDocumentDto
    {
        [Required]
        public Guid ContractId { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; } = string.Empty;
    }
}