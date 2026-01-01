using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class AssetSubCategory : BaseEntity
    {
        public Guid AssetCategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        public AssetCategory? AssetCategory { get; set; }
        public ICollection<Asset> Assets { get; set; } = new List<Asset>();
    }
}
