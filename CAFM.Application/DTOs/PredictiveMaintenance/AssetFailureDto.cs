using System;

namespace CAFM.Application.DTOs.PredictiveMaintenance
{
    public class AssetFailureDto
    {
        public Guid Id { get; set; }
        public int TenantId { get; set; }
        public Guid AssetId { get; set; }
        public Guid? WorkOrderId { get; set; }
        public string FailureType { get; set; } = string.Empty;
        public string? RootCause { get; set; }
        public int DowntimeMinutes { get; set; }
        public DateTime FailureDate { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAssetFailureDto
    {
        public Guid AssetId { get; set; }
        public Guid? WorkOrderId { get; set; }
        public string FailureType { get; set; } = string.Empty;
        public string? RootCause { get; set; }
        public int DowntimeMinutes { get; set; }
        public DateTime FailureDate { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateAssetFailureDto
    {
        public Guid Id { get; set; }
        public string FailureType { get; set; } = string.Empty;
        public string? RootCause { get; set; }
        public int DowntimeMinutes { get; set; }
        public DateTime FailureDate { get; set; }
        public string? Description { get; set; }
    }
}