using CAFM.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace CAFM.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IAssetRepository AssetRepository { get; }
        IWorkOrderRepository WorkOrderRepository { get; }
        IAssetFailureRepository AssetFailureRepository { get; }
        IAssetConditionReadingRepository AssetConditionReadingRepository { get; }
        IAssetPredictiveSignalRepository AssetPredictiveSignalRepository { get; }
        IAlertRepository AlertRepository { get; }
        
        // Production-grade feature repositories
        IAuditLogRepository AuditLogs { get; }
        ITenantPlanRepository TenantPlans { get; }
        IBackgroundJobRepository BackgroundJobs { get; }
        IFeatureFlagRepository FeatureFlags { get; }
        ICacheEntryRepository CacheEntries { get; }
        
        Task<int> CompleteAsync();
    }
}