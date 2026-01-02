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
    public class ContractRepository : Repository<Contract>, IContractRepository
    {
        public ContractRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Contract>> GetByVendorIdAsync(Guid vendorId)
        {
            return await _dbSet
                .Where(c => c.VendorId == vendorId && !c.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<Contract>> GetByAssetIdAsync(Guid assetId)
        {
            return await _dbSet
                .Where(c => c.ContractAssets.Any(ca => ca.AssetId == assetId) && !c.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<Contract>> GetExpiringContractsAsync(int days)
        {
            var futureDate = DateTime.UtcNow.AddDays(days);
            return await _dbSet
                .Where(c => c.EndDate <= futureDate && c.IsActive && !c.IsDeleted)
                .ToListAsync();
        }

        public async Task<Contract?> GetByContractNumberAsync(string contractNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(c => c.ContractNumber == contractNumber && !c.IsDeleted);
        }
    }
}