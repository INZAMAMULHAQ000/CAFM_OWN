using CAFM.Application.Interfaces.Services;
using CAFM.Application.Mappings;
using CAFM.Application.Services;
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
builder.Services.AddScoped<IWorkOrderService, WorkOrderService>();
builder.Services.AddScoped<IWorkOrderTaskService, WorkOrderTaskService>();
builder.Services.AddScoped<IWorkOrderCommentService, WorkOrderCommentService>();
builder.Services.AddScoped<IWorkOrderAttachmentService, WorkOrderAttachmentService>();

builder.Services.AddScoped<IPpmService, PpmService>();
builder.Services.AddScoped<IPpmChecklistItemService, PpmChecklistItemService>();

builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<IComplaintCommentService, ComplaintCommentService>();
builder.Services.AddScoped<IComplaintAttachmentService, ComplaintAttachmentService>();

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
