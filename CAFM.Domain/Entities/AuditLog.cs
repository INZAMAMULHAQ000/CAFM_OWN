using System;
using System.Text.Json;
using CAFM.Domain.Common;

namespace CAFM.Domain.Entities
{
    public class AuditLog : BaseEntity, ITenantAwareEntity
    {
        public int TenantId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public Guid EntityId { get; set; }
        public string Action { get; set; } = string.Empty; // Create, Update, Delete
        public string? OldValues { get; set; } // JSON string of old values
        public string? NewValues { get; set; } // JSON string of new values
        public string? ChangedColumns { get; set; } // Comma-separated list of changed columns
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
    }
}