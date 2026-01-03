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
    public class AssetFailureRepository : Repository<AssetFailure>, IAssetFailureRepository
    {
        public AssetFailureRepository(TenantAwareDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AssetFailure>> GetByAssetIdAsync(Guid assetId)
        {
            return await _dbSet
                .Where(f => f.AssetId == assetId)
                .OrderByDescending(f => f.FailureDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetFailure>> GetByWorkOrderIdAsync(Guid workOrderId)
        {
            return await _dbSet
                .Where(f => f.WorkOrderId == workOrderId)
                .OrderByDescending(f => f.FailureDate)
                .ToListAsync();
        }
    }
}