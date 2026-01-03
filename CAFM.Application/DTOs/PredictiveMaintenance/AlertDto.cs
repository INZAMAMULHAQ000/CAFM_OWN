using System;

namespace CAFM.Application.DTOs.PredictiveMaintenance
{
    public class AlertDto
    {
        public Guid Id { get; set; }
        public int TenantId { get; set; }
        public Guid? AssetId { get; set; }
        public string AlertType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Priority { get; set; } // 1-4: Low, Medium, High, Critical
        public int Status { get; set; } // 1-5: New, Acknowledged, InProgress, Resolved, Closed
        public DateTime? ResolvedAt { get; set; }
        public string? ResolvedBy { get; set; }
        public string? ResolutionNotes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateAlertDto
    {
        public Guid? AssetId { get; set; }
        public string AlertType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Priority { get; set; } = 2; // Medium by default
    }

    public class UpdateAlertDto
    {
        public Guid Id { get; set; }
        public int Status { get; set; } // 1-5: New, Acknowledged, InProgress, Resolved, Closed
        public string? ResolutionNotes { get; set; }
    }

    public class ResolveAlertDto
    {
        public Guid Id { get; set; }
        public string? ResolutionNotes { get; set; }
    }
}