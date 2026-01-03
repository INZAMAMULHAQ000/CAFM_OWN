using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class WorkOrderTask : BaseEntity
    {
        public Guid WorkOrderId { get; set; }
        public WorkOrder? WorkOrder { get; set; }
        
        public string TaskDescription { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? CompletedBy { get; set; }
        
        // Status field for mobile compatibility
        public int Status { get; set; }
    }
}
