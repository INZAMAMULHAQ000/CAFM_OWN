using System;

namespace CAFM.Application.DTOs.WorkOrder
{
    public class StartWorkOrderRequestDto
    {
        public string? TechnicianRemarks { get; set; }
        public DateTime? StartedAt { get; set; } = DateTime.UtcNow;
    }
}