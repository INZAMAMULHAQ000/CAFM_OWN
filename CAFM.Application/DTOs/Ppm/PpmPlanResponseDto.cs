using System;
using System.Collections.Generic;
using CAFM.Domain.Entities;

namespace CAFM.Application.DTOs.Ppm
{
    public class PpmPlanResponseDto
    {
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty;
        public string MaintenanceName { get; set; } = string.Empty;
        public FrequencyType FrequencyType { get; set; }
        public int FrequencyInterval { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid PriorityId { get; set; }
        public string PriorityName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<PpmChecklistItemResponseDto> ChecklistItems { get; set; } = new List<PpmChecklistItemResponseDto>();
        public DateTime CreatedAt { get; set; }
    }
}
