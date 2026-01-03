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
    public class AssetConditionReadingRepository : Repository<AssetConditionReading>, IAssetConditionReadingRepository
    {
        public AssetConditionReadingRepository(TenantAwareDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AssetConditionReading>> GetByAssetIdAsync(Guid assetId)
        {
            return await _dbSet
                .Where(r => r.AssetId == assetId)
                .OrderByDescending(r => r.RecordedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetConditionReading>> GetByAssetIdAndParameterAsync(Guid assetId, string parameter)
        {
            return await _dbSet
                .Where(r => r.AssetId == assetId && r.Parameter.ToLower() == parameter.ToLower())
                .OrderByDescending(r => r.RecordedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetConditionReading>> GetByAssetIdAndDateRangeAsync(Guid assetId, DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(r => r.AssetId == assetId && r.RecordedAt >= startDate && r.RecordedAt <= endDate)
                .OrderByDescending(r => r.RecordedAt)
                .ToListAsync();
        }
    }
}