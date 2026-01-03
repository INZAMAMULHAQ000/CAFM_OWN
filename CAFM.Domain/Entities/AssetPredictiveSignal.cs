using System.ComponentModel.DataAnnotations;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class AssetPredictiveSignal : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        
        public Guid AssetId { get; set; }
        public Asset? Asset { get; set; }
        
        public int AssetRiskScore { get; set; } // 0-100
        
        public double FailureProbability { get; set; } // 0.0 - 1.0
        
        public DateTime LastEvaluatedAt { get; set; }
        
        [MaxLength(500)]
        public string? EvaluationMethod { get; set; } // Rule-based, ML-model-name, etc.
        
        [MaxLength(500)]
        public string? Recommendations { get; set; }
        
        public bool IsActive { get; set; } = true;
    }
}