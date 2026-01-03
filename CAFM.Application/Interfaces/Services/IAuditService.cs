using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Domain.Entities;

namespace CAFM.Application.Interfaces.Services
{
    public interface IAuditService
    {
        Task LogAsync(string userId, string userName, string entityType, Guid entityId, string action, 
            Dictionary<string, object>? oldValues = null, Dictionary<string, object>? newValues = null, 
            List<string>? changedColumns = null, string? ipAddress = null, string? userAgent = null);
        
        Task<IEnumerable<AuditLog>> GetAuditLogsByEntityAsync(string entityType, Guid entityId, int tenantId);
        Task<IEnumerable<AuditLog>> GetAuditLogsByUserAsync(string userId, int tenantId, DateTime? from = null, DateTime? to = null);
        Task<IEnumerable<AuditLog>> GetAuditLogsAsync(int tenantId, string? entityType = null, string? action = null, DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 50);
        Task<int> GetAuditLogsCountAsync(int tenantId, string? entityType = null, string? action = null, DateTime? from = null, DateTime? to = null);
    }
}