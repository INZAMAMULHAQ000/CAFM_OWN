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
    public class ContractServiceScopeRepository : Repository<ContractServiceScope>, IContractServiceScopeRepository
    {
        public ContractServiceScopeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ContractServiceScope>> GetByContractIdAsync(Guid contractId)
        {
            return await _dbSet
                .Where(css => css.ContractId == contractId && !css.IsDeleted)
                .ToListAsync();
        }
    }
}