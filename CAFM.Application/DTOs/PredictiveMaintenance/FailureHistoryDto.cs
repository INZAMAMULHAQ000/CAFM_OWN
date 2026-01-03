using System;

namespace CAFM.Application.DTOs.PredictiveMaintenance
{
    public class FailureHistoryDto
    {
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty;
        public string AssetCode { get; set; } = string.Empty;
        public string FailureType { get; set; } = string.Empty;
        public string? RootCause { get; set; }
        public int DowntimeMinutes { get; set; }
        public DateTime FailureDate { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}