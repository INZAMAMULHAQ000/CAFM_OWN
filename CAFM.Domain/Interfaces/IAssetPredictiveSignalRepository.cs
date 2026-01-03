using CAFM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Domain.Interfaces
{
    public interface IAssetPredictiveSignalRepository : IRepository<AssetPredictiveSignal>
    {
        Task<IEnumerable<AssetPredictiveSignal>> GetByAssetIdAsync(Guid assetId);
    }
}