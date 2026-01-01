using System;
using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.AssetSubCategory
{
    public class UpdateAssetSubCategoryDto
    {
        public Guid Id { get; set; }
        public Guid AssetCategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;
    }
}
