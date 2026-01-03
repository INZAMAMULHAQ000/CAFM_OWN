using CAFM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Domain.Interfaces
{
    public interface IAssetFailureRepository : IRepository<AssetFailure>
    {
        Task<IEnumerable<AssetFailure>> GetByAssetIdAsync(Guid assetId);
        Task<IEnumerable<AssetFailure>> GetByWorkOrderIdAsync(Guid workOrderId);
    }
}