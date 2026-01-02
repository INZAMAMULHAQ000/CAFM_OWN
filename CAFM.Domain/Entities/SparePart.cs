using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public enum UnitOfMeasure
    {
        Nos,
        Meter,
        Kg,
        Litre
    }

    public class SparePart : BaseEntity
    {
        public Guid SpareCategoryId { get; set; }
        public string PartCode { get; set; } = string.Empty; // Unique
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public UnitOfMeasure Unit { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Placeholder for future cost tracking
        public decimal? UnitCost { get; set; }
        
        // Navigation properties
        public virtual SpareCategory? SpareCategory { get; set; }
        public virtual ICollection<InventoryStock> InventoryStocks { get; set; } = new List<InventoryStock>();
        public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();
        public virtual ICollection<WorkOrderSpare> WorkOrderSpares { get; set; } = new List<WorkOrderSpare>();
    }
}