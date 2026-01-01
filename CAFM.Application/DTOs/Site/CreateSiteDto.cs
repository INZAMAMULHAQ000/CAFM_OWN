using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.Site
{
    public class CreateSiteDto
    {
        [Required]
        public Guid ClientId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;
    }
}
