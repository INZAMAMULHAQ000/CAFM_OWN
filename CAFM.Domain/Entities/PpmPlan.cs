using CAFM.Domain.Common;
using System;
using System.Collections.Generic;

namespace CAFM.Domain.Entities
{
    public enum FrequencyType
    {
        Daily,
        Weekly,
        Monthly,
        Quarterly,
        HalfYearly,
        Yearly
    }

    public class PpmPlan : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        public Guid AssetId { get; set; }
        public Asset? Asset { get; set; }
        
        public string MaintenanceName { get; set; } = string.Empty;
        
        public FrequencyType FrequencyType { get; set; }
        public int FrequencyInterval { get; set; } // e.g. every 2 months
        
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        
        public Guid PriorityId { get; set; }
        public Priority? Priority { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public ICollection<PpmChecklistItem> ChecklistItems { get; set; } = new List<PpmChecklistItem>();
        public ICollection<PpmSchedule> Schedules { get; set; } = new List<PpmSchedule>();
    }
}
