using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.Client
{
    public class UpdateClientDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
