using System;

namespace CAFM.Application.DTOs.Ppm
{
    public class PpmScheduleResponseDto
    {
        public Guid Id { get; set; }
        public Guid PpmPlanId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public bool IsWorkOrderCreated { get; set; }
        public Guid? WorkOrderId { get; set; }
        public string? WorkOrderNumber { get; set; }
    }
}
