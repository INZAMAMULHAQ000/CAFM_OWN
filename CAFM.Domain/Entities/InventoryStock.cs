using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class InventoryStock : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        public Guid SparePartId { get; set; }
        public Guid LocationId { get; set; } // Store/Location
        public int QuantityOnHand { get; set; }
        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual SparePart? SparePart { get; set; }
        public virtual Location? Location { get; set; }
        public virtual ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();
    }
}