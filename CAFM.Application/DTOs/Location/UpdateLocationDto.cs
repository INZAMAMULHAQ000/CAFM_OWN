using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.Location
{
    public class UpdateLocationDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public double AreaSqFt { get; set; }
    }
}
