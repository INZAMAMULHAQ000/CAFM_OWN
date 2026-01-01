using System;

namespace CAFM.Application.DTOs.AssetSubCategory
{
    public class AssetSubCategoryResponseDto
    {
        public Guid Id { get; set; }
        public Guid AssetCategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
