using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.Building
{
    public class UpdateBuildingDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
