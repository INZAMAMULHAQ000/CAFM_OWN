using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class Tenant : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        
        // Navigation properties
        public virtual ICollection<User> Users { get; set; } = new List<User>();
        public virtual ICollection<Asset> Assets { get; set; } = new List<Asset>();
        public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
        public virtual ICollection<PpmPlan> PpmPlans { get; set; } = new List<PpmPlan>();
        public virtual ICollection<Vendor> Vendors { get; set; } = new List<Vendor>();
        public virtual ICollection<InventoryStock> InventoryStocks { get; set; } = new List<InventoryStock>();
    }
}