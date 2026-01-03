using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class Alert : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        
        public Guid? AssetId { get; set; }
        public Asset? Asset { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string AlertType { get; set; } = string.Empty; // HighRisk, FrequentBreakdown, MTTRIncrease, etc.
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? Description { get; set; }
        
        public AlertPriority Priority { get; set; } = AlertPriority.Medium;
        
        public AlertStatus Status { get; set; } = AlertStatus.New;
        
        public DateTime? ResolvedAt { get; set; }
        
        public string? ResolvedBy { get; set; }
        
        [MaxLength(500)]
        public string? ResolutionNotes { get; set; }
    }
    
    public enum AlertPriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }
    
    public enum AlertStatus
    {
        New = 1,
        Acknowledged = 2,
        InProgress = 3,
        Resolved = 4,
        Closed = 5
    }
}