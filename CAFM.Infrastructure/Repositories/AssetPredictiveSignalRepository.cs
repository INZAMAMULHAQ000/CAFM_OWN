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
    public class AssetPredictiveSignalRepository : Repository<AssetPredictiveSignal>, IAssetPredictiveSignalRepository
    {
        public AssetPredictiveSignalRepository(TenantAwareDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AssetPredictiveSignal>> GetByAssetIdAsync(Guid assetId)
        {
            return await _dbSet
                .Where(s => s.AssetId == assetId)
                .OrderByDescending(s => s.LastEvaluatedAt)
                .ToListAsync();
        }
    }
}