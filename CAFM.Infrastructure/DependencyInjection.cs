using CAFM.Domain.Interfaces;
using CAFM.Infrastructure.Data;
using CAFM.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CAFM.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<TenantAwareDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(TenantAwareDbContext).Assembly.FullName)));

            // Register the ApplicationDbContext as well for compatibility with existing code
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(TenantAwareDbContext).Assembly.FullName)));

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            services.AddScoped<IPriorityRepository, PriorityRepository>();
            services.AddScoped<IStatusRepository, StatusRepository>();
            services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();
            services.AddScoped<IWorkOrderTaskRepository, WorkOrderTaskRepository>();
            services.AddScoped<IWorkOrderCommentRepository, WorkOrderCommentRepository>();
            services.AddScoped<IWorkOrderAttachmentRepository, WorkOrderAttachmentRepository>();

            // Vendor Management Repositories
            services.AddScoped<IVendorRepository, VendorRepository>();
            services.AddScoped<IContractRepository, ContractRepository>();
            services.AddScoped<IContractAssetRepository, ContractAssetRepository>();
            services.AddScoped<IContractServiceScopeRepository, ContractServiceScopeRepository>();
            services.AddScoped<IContractDocumentRepository, ContractDocumentRepository>();

            // Asset Management Repositories
            services.AddScoped<IAssetRepository, AssetRepository>();

            // Inventory Management Repositories
            services.AddScoped<IWorkOrderSpareRepository, WorkOrderSpareRepository>();
            services.AddScoped<ISparePartRepository, SparePartRepository>();
            services.AddScoped<IInventoryStockRepository, InventoryStockRepository>();

            services.AddScoped<IPpmPlanRepository, PpmPlanRepository>();
            services.AddScoped<IPpmScheduleRepository, PpmScheduleRepository>();
            services.AddScoped<IPpmChecklistItemRepository, PpmChecklistItemRepository>();

            services.AddScoped<IComplaintRepository, ComplaintRepository>();
            services.AddScoped<IComplaintCommentRepository, ComplaintCommentRepository>();
            services.AddScoped<IComplaintAttachmentRepository, ComplaintAttachmentRepository>();

            // Authentication & Multi-tenancy Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITenantRepository, TenantRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            // Predictive Maintenance Repositories
            services.AddScoped<IAssetFailureRepository, AssetFailureRepository>();
            services.AddScoped<IAssetConditionReadingRepository, AssetConditionReadingRepository>();
            services.AddScoped<IAssetPredictiveSignalRepository, AssetPredictiveSignalRepository>();
            services.AddScoped<IAlertRepository, AlertRepository>();

            // Production-Grade Feature Repositories
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();
            services.AddScoped<ITenantPlanRepository, TenantPlanRepository>();
            services.AddScoped<IBackgroundJobRepository, BackgroundJobRepository>();
            services.AddScoped<IFeatureFlagRepository, FeatureFlagRepository>();
            services.AddScoped<ICacheEntryRepository, CacheEntryRepository>();

            return services;
        }
    }
}
