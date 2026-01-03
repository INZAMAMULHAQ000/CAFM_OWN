using System;

namespace CAFM.Application.DTOs.WorkOrder
{
    public class CompleteWorkOrderRequestDto
    {
        public string? TechnicianRemarks { get; set; }
        public TimeSpan? TimeSpent { get; set; }
        public DateTime? CompletedAt { get; set; } = DateTime.UtcNow;
    }
}