using AutoMapper;
using CAFM.Application.Interfaces.Services;
using CAFM.Application.Mappings;
using CAFM.Application.Services;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure;
using Microsoft.EntityFrameworkCore;
using CAFM.API.Extensions;
using CAFM.API.Middleware;
using CAFM.Infrastructure.Jobs;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add JWT Configuration
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

// Add Infrastructure Layer
builder.Services.AddInfrastructure(builder.Configuration);

// Add Application Layer
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// Register Services
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ISiteService, SiteService>();
builder.Services.AddScoped<IBuildingService, BuildingService>();
builder.Services.AddScoped<IFloorService, FloorService>();
builder.Services.AddScoped<ILocationService, LocationService>();

// Register Asset Management Services
builder.Services.AddScoped<IAssetCategoryService, AssetCategoryService>();
builder.Services.AddScoped<IAssetSubCategoryService, AssetSubCategoryService>();
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<IAssetWarrantyService, AssetWarrantyService>();
builder.Services.AddScoped<IAssetDocumentService, AssetDocumentService>();

// Register Work Order Management Services
builder.Services.AddScoped<IPriorityService, PriorityService>();
builder.Services.AddScoped<IStatusService, StatusService>();
//builder.Services.AddScoped<IWorkOrderService, WorkOrderService>(); // Commented out to use custom registration below
// Custom registration for WorkOrderService with ContractAssetService dependency
builder.Services.AddScoped<IWorkOrderService>(provider =>
    new WorkOrderService(
        provider.GetRequiredService<IWorkOrderRepository>(),
        provider.GetRequiredService<IPriorityRepository>(),
        provider.GetRequiredService<IStatusRepository>(),
        provider.GetRequiredService<IWorkOrderTaskRepository>(),
        provider.GetRequiredService<IComplaintRepository>(),
        provider.GetRequiredService<IContractAssetService>(),
        provider.GetRequiredService<IMapper>()
    ));

// Custom registration for MobileWorkOrderService
builder.Services.AddScoped<IMobileWorkOrderService>(provider =>
    new MobileWorkOrderService(
        provider.GetRequiredService<IWorkOrderRepository>(),
        provider.GetRequiredService<IWorkOrderTaskRepository>(),
        provider.GetRequiredService<IWorkOrderAttachmentRepository>(),
        provider.GetRequiredService<IStatusRepository>(),
        provider.GetRequiredService<IMapper>()
    ));
builder.Services.AddScoped<IWorkOrderTaskService, WorkOrderTaskService>();
builder.Services.AddScoped<IWorkOrderCommentService, WorkOrderCommentService>();
builder.Services.AddScoped<IWorkOrderAttachmentService, WorkOrderAttachmentService>();

builder.Services.AddScoped<IPpmService, PpmService>();
builder.Services.AddScoped<IPpmChecklistItemService, PpmChecklistItemService>();

builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<IComplaintCommentService, ComplaintCommentService>();
builder.Services.AddScoped<IComplaintAttachmentService, ComplaintAttachmentService>();

// Register Inventory Management Services
builder.Services.AddScoped<ISpareCategoryService, SpareCategoryService>();
builder.Services.AddScoped<ISparePartService, SparePartService>();
builder.Services.AddScoped<IInventoryStockService, InventoryStockService>();
builder.Services.AddScoped<IInventoryTransactionService, InventoryTransactionService>();
builder.Services.AddScoped<IWorkOrderSpareService, WorkOrderSpareService>();
builder.Services.AddScoped<IInventoryManagementService, InventoryManagementService>();

// Register Mobile Services
// Note: IMobileWorkOrderService is registered with custom registration above
builder.Services.AddScoped<IMobileAssetService, MobileAssetService>();
builder.Services.AddScoped<IMobileAttachmentService>(provider =>
    new MobileAttachmentService(
        provider.GetRequiredService<IWorkOrderAttachmentRepository>(),
        provider.GetRequiredService<IWorkOrderRepository>(),
        provider.GetRequiredService<IMobileWorkOrderService>()
    ));

// Register Vendor & AMC Management Services
builder.Services.AddScoped<IVendorService, VendorService>();
builder.Services.AddScoped<IContractService, ContractService>();
builder.Services.AddScoped<IContractAssetService, ContractAssetService>();
builder.Services.AddScoped<IContractServiceScopeService, ContractServiceScopeService>();
builder.Services.AddScoped<IContractDocumentService, ContractDocumentService>();

// Register Reporting Services
builder.Services.AddScoped<ISlaService, SlaService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

// Register Authentication & Authorization Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITenantContextService, TenantContextService>();

// Register Predictive Maintenance Services
builder.Services.AddScoped<IAssetFailureService, AssetFailureService>();
builder.Services.AddScoped<IAssetConditionReadingService, AssetConditionReadingService>();
builder.Services.AddScoped<IAssetPredictiveSignalService, AssetPredictiveSignalService>();
builder.Services.AddScoped<IAlertService, AlertService>();
builder.Services.AddScoped<IPredictiveMaintenanceService, PredictiveMaintenanceService>();

// Register Production-Grade Services
// Audit Service
builder.Services.AddScoped<IAuditService, AuditService>();

// Cache Service
builder.Services.AddScoped<ICacheService, CacheService>();

// Correlation Service
builder.Services.AddScoped<ICorrelationService, CorrelationService>();

// Logging Service
builder.Services.AddScoped<ILoggingService, LoggingService>();

// Feature Flag Service
builder.Services.AddScoped<IFeatureFlagService, FeatureFlagService>();

// Background Job Service
builder.Services.AddScoped<IBackgroundJobService, BackgroundJobService>();

// Register Background Job Implementations
builder.Services.AddScoped<SlaBreachCheckerJob>();
builder.Services.AddScoped<PpmScheduleProcessorJob>();
builder.Services.AddScoped<PredictiveAlertEvaluationJob>();

// Register Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<HealthChecks.DatabaseHealthCheck>("database")
    .AddCheck<HealthChecks.CacheHealthCheck>("cache")
    .AddCheck<HealthChecks.TenantHealthCheck>("tenant");

// Add Hangfire for Background Jobs
builder.Services.AddHangfire(configuration => configuration
    .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

// Register Background Job Startup Service
builder.Services.AddHostedService<BackgroundJobStartupService>();

builder.Services.AddControllers();

// Add JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "Bearer";
    options.DefaultChallengeScheme = "Bearer";
})
.AddJwtBearer(options =>
{
    var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
    if (jwtSettings != null)
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwtSettings.Secret))
        };
    }
});

// Add Authorization Policies
builder.Services.AddAuthorizationPolicies();

// Add HttpContext accessor for tenant context
builder.Services.AddHttpContextAccessor();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Run startup validation
using (var scope = app.Services.CreateScope())
{
    var startupValidationService = scope.ServiceProvider.GetRequiredService<StartupValidationService>();
    var isValid = startupValidationService.ValidateAsync().GetAwaiter().GetResult();
    
    if (!isValid)
    {
        throw new InvalidOperationException("Application startup validation failed");
    }
}

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionMiddleware>();

// Add Correlation ID Middleware
app.UseMiddleware<CorrelationIdMiddleware>();

// Add Tenant Validation Middleware
app.UseMiddleware<TenantValidationMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Add Health Checks
app.MapHealthChecks("/health");

// Add Hangfire Dashboard (only in development or with proper authentication)
#if DEBUG
app.UseHangfireDashboard();
#endif

app.UseHttpsRedirection();

// Add Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
