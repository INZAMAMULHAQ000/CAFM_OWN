using System;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.AssetDocument
{
    public class AssetDocumentResponseDto
    {
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
