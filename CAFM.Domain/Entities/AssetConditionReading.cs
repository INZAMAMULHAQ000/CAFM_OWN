using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class AssetConditionReading : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        
        public Guid AssetId { get; set; }
        public Asset? Asset { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Parameter { get; set; } = string.Empty; // Temperature, Vibration, Pressure, etc.
        
        public double Value { get; set; }
        
        [MaxLength(20)]
        public string? Unit { get; set; } // Celsius, Hz, PSI, etc.
        
        public DateTime RecordedAt { get; set; }
        
        [MaxLength(20)]
        public string Source { get; set; } = "Manual"; // Manual, IoT, etc.
        
        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}