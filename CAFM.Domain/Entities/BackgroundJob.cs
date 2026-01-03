using System;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class BackgroundJob : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        public string JobName { get; set; } = string.Empty;
        public string JobType { get; set; } = string.Empty; // e.g., "SlaBreachChecker", "PpmScheduleProcessor", "PredictiveAlertEvaluation"
        public string CronExpression { get; set; } = string.Empty;
        public bool IsEnabled { get; set; } = true;
        public DateTime? LastRunAt { get; set; }
        public DateTime? NextRunAt { get; set; }
        public string? LastResult { get; set; }
        public string? ErrorMessage { get; set; }
        public bool IsRunning { get; set; } = false;
    }
}