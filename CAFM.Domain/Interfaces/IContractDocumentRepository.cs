using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IContractDocumentRepository : IRepository<ContractDocument>
    {
        Task<IEnumerable<ContractDocument>> GetByContractIdAsync(Guid contractId);
    }
}