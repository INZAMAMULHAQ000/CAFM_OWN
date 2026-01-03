using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class AssetRepository : Repository<Asset>, IAssetRepository
    {
        public AssetRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Asset?> GetByAssetCodeAsync(string assetCode, int tenantId)
        {
            return await Context.Set<Asset>()
                .Where(a => a.AssetCode == assetCode && a.TenantId == tenantId)
                .FirstOrDefaultAsync();
        }
    }
}