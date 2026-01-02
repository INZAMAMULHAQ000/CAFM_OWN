using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class WorkOrderSpare : BaseEntity
    {
        public Guid WorkOrderId { get; set; }
        public Guid SparePartId { get; set; }
        public int QuantityUsed { get; set; }
        
        // Navigation properties
        public virtual WorkOrder? WorkOrder { get; set; }
        public virtual SparePart? SparePart { get; set; }
    }
}