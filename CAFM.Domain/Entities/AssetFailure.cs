using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class AssetFailure : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        
        public Guid AssetId { get; set; }
        public Asset? Asset { get; set; }
        
        public Guid? WorkOrderId { get; set; }
        public WorkOrder? WorkOrder { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string FailureType { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? RootCause { get; set; }
        
        public int DowntimeMinutes { get; set; }
        
        public DateTime FailureDate { get; set; }
        
        [MaxLength(500)]
        public string? Description { get; set; }
    }
}