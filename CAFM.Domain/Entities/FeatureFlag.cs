using System;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class FeatureFlag : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        public string FeatureName { get; set; } = string.Empty;
        public string FeatureCode { get; set; } = string.Empty; // Unique identifier for the feature
        public string Description { get; set; } = string.Empty;
        public bool IsEnabled { get; set; } = false;
        public string? Conditions { get; set; } // JSON string for complex conditions
        public DateTime? EnabledFrom { get; set; }
        public DateTime? EnabledUntil { get; set; }
        public string? RolloutPercentage { get; set; } // For gradual rollout
    }
}