using System;
using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.AssetDocument
{
    public class UpdateAssetDocumentDto
    {
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }

        public DocumentType DocumentType { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; } = string.Empty;
    }
}
