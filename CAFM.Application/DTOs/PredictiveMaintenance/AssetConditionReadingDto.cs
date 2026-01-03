using System;

namespace CAFM.Application.DTOs.PredictiveMaintenance
{
    public class AssetConditionReadingDto
    {
        public Guid Id { get; set; }
        public int TenantId { get; set; }
        public Guid AssetId { get; set; }
        public string Parameter { get; set; } = string.Empty;
        public double Value { get; set; }
        public string? Unit { get; set; }
        public DateTime RecordedAt { get; set; }
        public string Source { get; set; } = "Manual";
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAssetConditionReadingDto
    {
        public Guid AssetId { get; set; }
        public string Parameter { get; set; } = string.Empty;
        public double Value { get; set; }
        public string? Unit { get; set; }
        public DateTime? RecordedAt { get; set; } // If null, will be set to now
        public string Source { get; set; } = "Manual";
        public string? Notes { get; set; }
    }

    public class UpdateAssetConditionReadingDto
    {
        public Guid Id { get; set; }
        public double Value { get; set; }
        public string? Notes { get; set; }
    }
}