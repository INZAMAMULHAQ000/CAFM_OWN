using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.Floor
{
    public class UpdateFloorDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public int LevelNumber { get; set; }
    }
}
