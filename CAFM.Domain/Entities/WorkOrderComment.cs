using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class WorkOrderComment : BaseEntity
    {
        public Guid WorkOrderId { get; set; }
        public WorkOrder? WorkOrder { get; set; }
        
        public string Comment { get; set; } = string.Empty;
        public Guid CreatedByUserId { get; set; }
    }
}
