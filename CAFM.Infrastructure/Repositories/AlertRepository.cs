using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CAFM.Infrastructure.Repositories
{
    public class AlertRepository : Repository<Alert>, IAlertRepository
    {
        public AlertRepository(TenantAwareDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Alert>> GetByAssetIdAsync(Guid assetId)
        {
            return await _dbSet
                .Where(a => a.AssetId == assetId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Alert>> GetByPriorityAsync(int priority)
        {
            return await _dbSet
                .Where(a => (int)a.Priority == priority)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Alert>> GetByStatusAsync(int status)
        {
            return await _dbSet
                .Where(a => (int)a.Status == status)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Alert>> GetActiveAlertsAsync()
        {
            return await _dbSet
                .Where(a => (int)a.Status < (int)AlertStatus.Resolved)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Alert>> GetUnresolvedAlertsAsync()
        {
            return await _dbSet
                .Where(a => (int)a.Status < (int)AlertStatus.Resolved)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }
    }
}