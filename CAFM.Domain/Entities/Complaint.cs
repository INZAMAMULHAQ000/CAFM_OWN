using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public enum ComplaintCategory
    {
        Electrical,
        Plumbing,
        HVAC,
        Civil,
        IT,
        Other
    }

    public class Complaint : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        public string ComplaintNumber { get; set; } = string.Empty;
        
        public string RequesterName { get; set; } = string.Empty;
        public string RequesterContact { get; set; } = string.Empty;
        public string? RequesterEmail { get; set; }
        
        public Guid LocationId { get; set; }
        public Location? Location { get; set; }
        
        public Guid? AssetId { get; set; }
        public Asset? Asset { get; set; }
        
        public ComplaintCategory Category { get; set; }
        public string Description { get; set; } = string.Empty;
        
        public Guid PriorityId { get; set; }
        public Priority? Priority { get; set; }
        
        public Guid StatusId { get; set; }
        public Status? Status { get; set; }
        
        public Guid? WorkOrderId { get; set; }
        public WorkOrder? WorkOrder { get; set; }
        
        public DateTime? ClosedAt { get; set; }

        public ICollection<ComplaintComment> Comments { get; set; } = new List<ComplaintComment>();
        public ICollection<ComplaintAttachment> Attachments { get; set; } = new List<ComplaintAttachment>();
    }
}
