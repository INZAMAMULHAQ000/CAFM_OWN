using System;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.Ppm
{
    public class UpdatePpmPlanDto
    {
        public Guid Id { get; set; }
        public string MaintenanceName { get; set; } = string.Empty;
        public FrequencyType FrequencyType { get; set; }
        public int FrequencyInterval { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid PriorityId { get; set; }
        public bool IsActive { get; set; }
    }
}
