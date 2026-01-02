using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IContractServiceScopeRepository : IRepository<ContractServiceScope>
    {
        Task<IEnumerable<ContractServiceScope>> GetByContractIdAsync(Guid contractId);
    }
}