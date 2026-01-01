using CAFM.Domain.Common;
using System;

namespace CAFM.Domain.Entities
{
    public class PpmSchedule : BaseEntity
    {
        public Guid PpmPlanId { get; set; }
        public PpmPlan? PpmPlan { get; set; }
        
        public DateTime ScheduledDate { get; set; }
        
        public bool IsWorkOrderCreated { get; set; }
        
        public Guid? WorkOrderId { get; set; }
        public WorkOrder? WorkOrder { get; set; }
    }
}
