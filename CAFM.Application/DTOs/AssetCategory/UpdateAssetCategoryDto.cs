using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.AssetCategory
{
    public class UpdateAssetCategoryDto
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}
