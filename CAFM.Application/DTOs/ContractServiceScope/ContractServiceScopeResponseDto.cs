using System;

namespace CAFM.Application.DTOs.ContractServiceScope
{
    public class ContractServiceScopeResponseDto
    {
        public Guid Id { get; set; }
        public Guid ContractId { get; set; }
        public string ContractNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}