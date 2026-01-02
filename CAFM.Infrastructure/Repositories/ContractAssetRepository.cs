using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Repositories
{
    public class ContractAssetRepository : Repository<ContractAsset>, IContractAssetRepository
    {
        public ContractAssetRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ContractAsset>> GetByContractIdAsync(Guid contractId)
        {
            return await _dbSet
                .Where(ca => ca.ContractId == contractId && !ca.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<ContractAsset>> GetByAssetIdAsync(Guid assetId)
        {
            return await _dbSet
                .Where(ca => ca.AssetId == assetId && !ca.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<ContractAsset>> GetActiveContractAssetsByAssetIdAsync(Guid assetId)
        {
            return await _dbSet
                .Where(ca => ca.AssetId == assetId && 
                             ca.Contract != null && 
                             ca.Contract.IsActive && 
                             !ca.Contract.IsDeleted && 
                             !ca.IsDeleted)
                .ToListAsync();
        }
    }
}