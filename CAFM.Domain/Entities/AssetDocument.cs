using System;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public enum DocumentType
    {
        Manual,
        Invoice,
        Certificate
    }

    public class AssetDocument : BaseEntity
    {
        public Guid AssetId { get; set; }

        public DocumentType DocumentType { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; } = string.Empty;

        public Asset? Asset { get; set; }
    }
}
