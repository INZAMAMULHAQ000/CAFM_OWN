using CAFM.Domain.Entities;

namespace CAFM.Domain.Interfaces
{
    public interface IAssetRepository : IRepository<Asset>
    {
        Task<Asset?> GetByAssetCodeAsync(string assetCode, int tenantId);
    }
}