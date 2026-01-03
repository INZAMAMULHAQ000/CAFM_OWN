using System;

namespace CAFM.Application.DTOs.WorkOrderTask
{
    public class MobileWorkOrderTaskResponseDto
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Status { get; set; } // Using int instead of enum for mobile compatibility
        public DateTime? CompletedAt { get; set; }
        public string? CompletedBy { get; set; }
        public int AttachmentCount { get; set; }
    }
}