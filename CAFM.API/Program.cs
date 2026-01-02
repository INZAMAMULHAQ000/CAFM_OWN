using AutoMapper;
using CAFM.Application.Interfaces.Services;
using CAFM.Application.Mappings;
using CAFM.Application.Services;
using CAFM.Domain.Interfaces;
using CAFM.Infrastructure;
using Microsoft.EntityFrameworkCore;
using CAFM.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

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

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
