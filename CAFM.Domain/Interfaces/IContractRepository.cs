using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IContractRepository : IRepository<Contract>
    {
        Task<IEnumerable<Contract>> GetByVendorIdAsync(Guid vendorId);
        Task<IEnumerable<Contract>> GetByAssetIdAsync(Guid assetId);
        Task<IEnumerable<Contract>> GetExpiringContractsAsync(int days);
        Task<Contract?> GetByContractNumberAsync(string contractNumber);
    }
}