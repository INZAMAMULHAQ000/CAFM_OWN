using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class WorkOrderAttachment : BaseEntity
    {
        public Guid WorkOrderId { get; set; }
        public WorkOrder? WorkOrder { get; set; }
        
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
    }
}
