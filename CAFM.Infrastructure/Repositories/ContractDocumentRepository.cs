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
    public class ContractDocumentRepository : Repository<ContractDocument>, IContractDocumentRepository
    {
        public ContractDocumentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ContractDocument>> GetByContractIdAsync(Guid contractId)
        {
            return await _dbSet
                .Where(cd => cd.ContractId == contractId && !cd.IsDeleted)
                .ToListAsync();
        }
    }
}