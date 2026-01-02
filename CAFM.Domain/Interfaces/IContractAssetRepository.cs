using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IContractAssetRepository : IRepository<ContractAsset>
    {
        Task<IEnumerable<ContractAsset>> GetByContractIdAsync(Guid contractId);
        Task<IEnumerable<ContractAsset>> GetByAssetIdAsync(Guid assetId);
        Task<IEnumerable<ContractAsset>> GetActiveContractAssetsByAssetIdAsync(Guid assetId);
    }
}