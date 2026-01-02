using System;

namespace CAFM.Application.DTOs.ContractDocument
{
    public class ContractDocumentResponseDto
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public string ContractNumber { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}