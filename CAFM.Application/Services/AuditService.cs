using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CAFM.Application.Interfaces;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Application.Services
{
    public class AuditService : IAuditService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantContextService _tenantContextService;

        public AuditService(IUnitOfWork unitOfWork, ITenantContextService tenantContextService)
        {
            _unitOfWork = unitOfWork;
            _tenantContextService = tenantContextService;
        }

        public async Task LogAsync(string userId, string userName, string entityType, Guid entityId, string action,
            Dictionary<string, object>? oldValues = null, Dictionary<string, object>? newValues = null,
            List<string>? changedColumns = null, string? ipAddress = null, string? userAgent = null)
        {
            var tenantId = _tenantContextService.TenantId ?? 0;

            var auditLog = new AuditLog
            {
                TenantId = tenantId,
                UserId = userId,
                UserName = userName,
                EntityType = entityType,
                EntityId = entityId,
                Action = action,
                OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
                NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
                ChangedColumns = changedColumns != null ? string.Join(",", changedColumns) : null,
                IpAddress = ipAddress,
                UserAgent = userAgent
            };

            await _unitOfWork.AuditLogs.AddAsync(auditLog);
        }

        public async Task<IEnumerable<AuditLog>> GetAuditLogsByEntityAsync(string entityType, Guid entityId, int tenantId)
        {
            return await _unitOfWork.AuditLogs
                .GetQueryable()
                .Where(al => al.EntityType == entityType && al.EntityId == entityId && al.TenantId == tenantId)
                .OrderByDescending(al => al.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAuditLogsByUserAsync(string userId, int tenantId, DateTime? from = null, DateTime? to = null)
        {
            var query = _unitOfWork.AuditLogs
                .GetQueryable()
                .Where(al => al.UserId == userId && al.TenantId == tenantId);

            if (from.HasValue)
                query = query.Where(al => al.CreatedAt >= from.Value);

            if (to.HasValue)
                query = query.Where(al => al.CreatedAt <= to.Value);

            return await query
                .OrderByDescending(al => al.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAuditLogsAsync(int tenantId, string? entityType = null, string? action = null, DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 50)
        {
            var query = _unitOfWork.AuditLogs
                .GetQueryable()
                .Where(al => al.TenantId == tenantId);

            if (!string.IsNullOrEmpty(entityType))
                query = query.Where(al => al.EntityType == entityType);

            if (!string.IsNullOrEmpty(action))
                query = query.Where(al => al.Action == action);

            if (from.HasValue)
                query = query.Where(al => al.CreatedAt >= from.Value);

            if (to.HasValue)
                query = query.Where(al => al.CreatedAt <= to.Value);

            return await query
                .OrderByDescending(al => al.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetAuditLogsCountAsync(int tenantId, string? entityType = null, string? action = null, DateTime? from = null, DateTime? to = null)
        {
            var query = _unitOfWork.AuditLogs
                .GetQueryable()
                .Where(al => al.TenantId == tenantId);

            if (!string.IsNullOrEmpty(entityType))
                query = query.Where(al => al.EntityType == entityType);

            if (!string.IsNullOrEmpty(action))
                query = query.Where(al => al.Action == action);

            if (from.HasValue)
                query = query.Where(al => al.CreatedAt >= from.Value);

            if (to.HasValue)
                query = query.Where(al => al.CreatedAt <= to.Value);

            return await query.CountAsync();
        }
    }
}