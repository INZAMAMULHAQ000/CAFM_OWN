using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using System;
using System.Threading.Tasks;

namespace CAFM.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TenantAwareDbContext _context;
    
        public UnitOfWork(TenantAwareDbContext context)
        {
            _context = context;
            // Initialize existing repositories
            AssetRepository = new AssetRepository(_context);
            WorkOrderRepository = new WorkOrderRepository(_context);
            AssetFailureRepository = new AssetFailureRepository(_context);
            AssetConditionReadingRepository = new AssetConditionReadingRepository(_context);
            AssetPredictiveSignalRepository = new AssetPredictiveSignalRepository(_context);
            AlertRepository = new AlertRepository(_context);
                    
            // Initialize production-grade feature repositories
            AuditLogs = new AuditLogRepository(_context);
            TenantPlans = new TenantPlanRepository(_context);
            BackgroundJobs = new BackgroundJobRepository(_context);
            FeatureFlags = new FeatureFlagRepository(_context);
            CacheEntries = new CacheEntryRepository(_context);
        }
    
        public IAssetRepository AssetRepository { get; private set; }
        public IWorkOrderRepository WorkOrderRepository { get; private set; }
        public IAssetFailureRepository AssetFailureRepository { get; private set; }
        public IAssetConditionReadingRepository AssetConditionReadingRepository { get; private set; }
        public IAssetPredictiveSignalRepository AssetPredictiveSignalRepository { get; private set; }
        public IAlertRepository AlertRepository { get; private set; }
                
        // Production-grade feature repositories
        public IAuditLogRepository AuditLogs { get; private set; }
        public ITenantPlanRepository TenantPlans { get; private set; }
        public IBackgroundJobRepository BackgroundJobs { get; private set; }
        public IFeatureFlagRepository FeatureFlags { get; private set; }
        public ICacheEntryRepository CacheEntries { get; private set; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}