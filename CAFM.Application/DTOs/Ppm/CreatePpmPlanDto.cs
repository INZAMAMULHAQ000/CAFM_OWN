using System;
using System.Collections.Generic;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.Ppm
{
    public class CreatePpmPlanDto
    {
        public Guid AssetId { get; set; }
        public string MaintenanceName { get; set; } = string.Empty;
        public FrequencyType FrequencyType { get; set; }
        public int FrequencyInterval { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid PriorityId { get; set; }
        public List<CreatePpmChecklistItemDto> ChecklistItems { get; set; } = new List<CreatePpmChecklistItemDto>();
    }
}
