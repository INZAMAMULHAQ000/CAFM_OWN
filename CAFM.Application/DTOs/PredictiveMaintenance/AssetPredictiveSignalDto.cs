using System;

namespace CAFM.Application.DTOs.PredictiveMaintenance
{
    public class AssetPredictiveSignalDto
    {
        public Guid Id { get; set; }
        public int TenantId { get; set; }
        public Guid AssetId { get; set; }
        public int AssetRiskScore { get; set; } // 0-100
        public double FailureProbability { get; set; } // 0.0 - 1.0
        public DateTime LastEvaluatedAt { get; set; }
        public string? EvaluationMethod { get; set; }
        public string? Recommendations { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateAssetPredictiveSignalDto
    {
        public Guid AssetId { get; set; }
        public int AssetRiskScore { get; set; } // 0-100
        public double FailureProbability { get; set; } // 0.0 - 1.0
        public string? EvaluationMethod { get; set; }
        public string? Recommendations { get; set; }
    }

    public class UpdateAssetPredictiveSignalDto
    {
        public Guid Id { get; set; }
        public int AssetRiskScore { get; set; } // 0-100
        public double FailureProbability { get; set; } // 0.0 - 1.0
        public string? EvaluationMethod { get; set; }
        public string? Recommendations { get; set; }
        public bool IsActive { get; set; }
    }

    public class HighRiskAssetDto
    {
        public Guid AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty;
        public string AssetCode { get; set; } = string.Empty;
        public int AssetRiskScore { get; set; }
        public double FailureProbability { get; set; }
        public DateTime LastEvaluatedAt { get; set; }
    }
}