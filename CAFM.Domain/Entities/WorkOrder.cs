using CAFM.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace CAFM.Domain.Entities
{
    public enum WorkOrderType
    {
        Breakdown,
        Preventive,
        Inspection
    }

    public class WorkOrder : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        public string WorkOrderNumber { get; set; } = string.Empty;
        
        public Guid? AssetId { get; set; }
        public Asset? Asset { get; set; }
        
        public Guid? VendorId { get; set; }
        public Vendor? Vendor { get; set; }
        
        public Guid LocationId { get; set; }
        public Location? Location { get; set; }
        
        public WorkOrderType WorkOrderType { get; set; }
        
        public Guid PriorityId { get; set; }
        public Priority? Priority { get; set; }
        
        public Guid StatusId { get; set; }
        public Status? Status { get; set; }
        
        public DateTime? SLAStartTime { get; set; }
        public DateTime? SLAEndTime { get; set; }
        
        public Guid CreatedByUserId { get; set; }
        public Guid? AssignedToUserId { get; set; }
        
        public string Description { get; set; } = string.Empty;
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ClosedDate { get; set; }
        
        // Mobile-specific properties
        public string? TechnicianRemarks { get; set; }
        public TimeSpan? TimeSpent { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? PausedAt { get; set; }
        public bool IsPaused { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        public ICollection<WorkOrderTask> Tasks { get; set; } = new List<WorkOrderTask>();
        public ICollection<WorkOrderComment> Comments { get; set; } = new List<WorkOrderComment>();
        public ICollection<WorkOrderAttachment> Attachments { get; set; } = new List<WorkOrderAttachment>();
        public ICollection<WorkOrderSpare> WorkOrderSpares { get; set; } = new List<WorkOrderSpare>();
                
        // Predictive Maintenance
        public ICollection<AssetFailure> Failures { get; set; } = new List<AssetFailure>();
    }
}
