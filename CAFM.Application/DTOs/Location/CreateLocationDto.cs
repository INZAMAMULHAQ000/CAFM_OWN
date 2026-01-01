using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.Location
{
    public class CreateLocationDto
    {
        [Required]
        public Guid FloorId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public double AreaSqFt { get; set; }
    }
}
