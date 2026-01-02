using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public enum TransactionType
    {
        Issue,
        Return,
        Adjustment
    }

    public enum ReferenceType
    {
        WorkOrder,
        Manual
    }

    public class InventoryTransaction : BaseEntity
    {
        public Guid SparePartId { get; set; }
        public Guid InventoryStockId { get; set; }
        public TransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        public ReferenceType ReferenceType { get; set; }
        public Guid? ReferenceId { get; set; } // WorkOrderId or null for manual
        public string? Remarks { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual SparePart? SparePart { get; set; }
        public virtual InventoryStock? InventoryStock { get; set; }
    }
}