using System;

namespace CAFM.Application.DTOs.WorkOrder
{
    public class MobileUpdateWorkOrderDto
    {
        public Guid Id { get; set; }
        public string? TechnicianRemarks { get; set; }
        public TimeSpan? TimeSpent { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? PausedAt { get; set; }
        public bool IsPaused { get; set; }
        public Guid? StatusId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}