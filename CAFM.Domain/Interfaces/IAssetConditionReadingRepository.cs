using CAFM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CAFM.Domain.Interfaces
{
    public interface IAssetConditionReadingRepository : IRepository<AssetConditionReading>
    {
        Task<IEnumerable<AssetConditionReading>> GetByAssetIdAsync(Guid assetId);
        Task<IEnumerable<AssetConditionReading>> GetByAssetIdAndParameterAsync(Guid assetId, string parameter);
        Task<IEnumerable<AssetConditionReading>> GetByAssetIdAndDateRangeAsync(Guid assetId, DateTime startDate, DateTime endDate);
    }
}