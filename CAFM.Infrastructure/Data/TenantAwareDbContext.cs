using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Common;
using CAFM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Data
{
    public class TenantAwareDbContext : DbContext
    {
        private readonly ITenantContextService _tenantContextService;

        public TenantAwareDbContext(
            DbContextOptions<TenantAwareDbContext> options,
            ITenantContextService tenantContextService) : base(options)
        {
            _tenantContextService = tenantContextService;
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Site> Sites { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<Floor> Floors { get; set; }
        public DbSet<Location> Locations { get; set; }

        // Asset Management Entities
        public DbSet<AssetCategory> AssetCategories { get; set; }
        public DbSet<AssetSubCategory> AssetSubCategories { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetWarranty> AssetWarranties { get; set; }
        public DbSet<AssetDocument> AssetDocuments { get; set; }

        // Work Order Management Entities
        public DbSet<Priority> Priorities { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<WorkOrderTask> WorkOrderTasks { get; set; }
        public DbSet<WorkOrderComment> WorkOrderComments { get; set; }
        public DbSet<WorkOrderAttachment> WorkOrderAttachments { get; set; }

        // PPM Entities
        public DbSet<PpmPlan> PpmPlans { get; set; }
        public DbSet<PpmChecklistItem> PpmChecklistItems { get; set; }
        public DbSet<PpmSchedule> PpmSchedules { get; set; }

        // Complaint Management Entities
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<ComplaintComment> ComplaintComments { get; set; }
        public DbSet<ComplaintAttachment> ComplaintAttachments { get; set; }

        // Inventory Management Entities
        public DbSet<SpareCategory> SpareCategories { get; set; }
        public DbSet<SparePart> SpareParts { get; set; }
        public DbSet<InventoryStock> InventoryStocks { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<WorkOrderSpare> WorkOrderSpares { get; set; }

        // Vendor Management Entities
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ContractAsset> ContractAssets { get; set; }
        public DbSet<ContractServiceScope> ContractServiceScopes { get; set; }
        public DbSet<ContractDocument> ContractDocuments { get; set; }

        // Authentication & Multi-tenancy Entities
        public DbSet<User> Users { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        
        // Predictive Maintenance Entities
        public DbSet<AssetFailure> AssetFailures { get; set; }
        public DbSet<AssetConditionReading> AssetConditionReadings { get; set; }
        public DbSet<AssetPredictiveSignal> AssetPredictiveSignals { get; set; }
        public DbSet<Alert> Alerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Soft Delete Query Filter
            modelBuilder.Entity<Client>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Site>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Building>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Floor>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Location>().HasQueryFilter(e => !e.IsDeleted);

            // Tenant-aware filters for entities that have TenantId
            modelBuilder.Entity<Asset>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);
            modelBuilder.Entity<WorkOrder>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);
            modelBuilder.Entity<PpmPlan>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);
            modelBuilder.Entity<Vendor>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);
            modelBuilder.Entity<InventoryStock>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);
            modelBuilder.Entity<Contract>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);
            modelBuilder.Entity<Complaint>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);

            // For entities that don't have TenantId (like Tenant itself), only apply soft delete filter
            modelBuilder.Entity<Tenant>().HasQueryFilter(e => !e.IsDeleted);

            // For User entity, allow SuperAdmin to see all users, but others only see their tenant's users
            modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted && 
                (_tenantContextService.IsSuperAdmin || e.TenantId == _tenantContextService.TenantId));
            
            // Predictive Maintenance Tenant-aware filters
            modelBuilder.Entity<AssetFailure>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);
            modelBuilder.Entity<AssetConditionReading>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);
            modelBuilder.Entity<AssetPredictiveSignal>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);
            modelBuilder.Entity<Alert>().HasQueryFilter(e => !e.IsDeleted && e.TenantId == _tenantContextService.TenantId);

            // Complaint Soft Delete Filters
            modelBuilder.Entity<ComplaintComment>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<ComplaintAttachment>().HasQueryFilter(e => !e.IsDeleted);

            // Inventory Management Soft Delete Filters
            modelBuilder.Entity<SpareCategory>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<SparePart>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<InventoryTransaction>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<WorkOrderSpare>().HasQueryFilter(e => !e.IsDeleted);

            // Vendor Management Soft Delete Filters
            modelBuilder.Entity<ContractAsset>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<ContractServiceScope>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<ContractDocument>().HasQueryFilter(e => !e.IsDeleted);

            // Asset Soft Delete Filters
            modelBuilder.Entity<AssetCategory>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AssetSubCategory>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AssetWarranty>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AssetDocument>().HasQueryFilter(e => !e.IsDeleted);

            // Work Order Management Query Filters
            modelBuilder.Entity<Priority>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Status>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<WorkOrderTask>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<WorkOrderComment>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<WorkOrderAttachment>().HasQueryFilter(e => !e.IsDeleted);

            // PPM Query Filters
            modelBuilder.Entity<PpmChecklistItem>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<PpmSchedule>().HasQueryFilter(e => !e.IsDeleted);

            // Configure Relationships
            // Client -> Sites
            modelBuilder.Entity<Client>()
                .HasMany(c => c.Sites)
                .WithOne(s => s.Client)
                .HasForeignKey(s => s.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Site -> Buildings
            modelBuilder.Entity<Site>()
                .HasMany(s => s.Buildings)
                .WithOne(b => b.Site)
                .HasForeignKey(b => b.SiteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Building -> Floors
            modelBuilder.Entity<Building>()
                .HasMany(b => b.Floors)
                .WithOne(f => f.Building)
                .HasForeignKey(f => f.BuildingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Floor -> Locations
            modelBuilder.Entity<Floor>()
                .HasMany(f => f.Locations)
                .WithOne(l => l.Floor)
                .HasForeignKey(l => l.FloorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Asset Management Relationships

            // AssetCategory -> AssetSubCategories
            modelBuilder.Entity<AssetCategory>()
                .HasMany(c => c.SubCategories)
                .WithOne(s => s.AssetCategory)
                .HasForeignKey(s => s.AssetCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // AssetCategory -> Assets
            modelBuilder.Entity<AssetCategory>()
                .HasMany(c => c.Assets)
                .WithOne(a => a.AssetCategory)
                .HasForeignKey(a => a.AssetCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // AssetSubCategory -> Assets
            modelBuilder.Entity<AssetSubCategory>()
                .HasMany(s => s.Assets)
                .WithOne(a => a.AssetSubCategory)
                .HasForeignKey(a => a.AssetSubCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Location -> Assets
            modelBuilder.Entity<Location>()
                .HasMany<Asset>() 
                .WithOne(a => a.Location)
                .HasForeignKey(a => a.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Asset -> Warranties
            modelBuilder.Entity<Asset>()
                .HasMany(a => a.Warranties)
                .WithOne(w => w.Asset)
                .HasForeignKey(w => w.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Asset -> Documents
            modelBuilder.Entity<Asset>()
                .HasMany(a => a.Documents)
                .WithOne(d => d.Asset)
                .HasForeignKey(d => d.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Asset Code Unique
            modelBuilder.Entity<Asset>()
                .HasIndex(a => a.AssetCode)
                .IsUnique();

            // Work Order Relationships

            // WorkOrder -> Tasks
            modelBuilder.Entity<WorkOrder>()
                .HasMany(w => w.Tasks)
                .WithOne(t => t.WorkOrder)
                .HasForeignKey(t => t.WorkOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // WorkOrder -> Comments
            modelBuilder.Entity<WorkOrder>()
                .HasMany(w => w.Comments)
                .WithOne(c => c.WorkOrder)
                .HasForeignKey(c => c.WorkOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // WorkOrder -> Attachments
            modelBuilder.Entity<WorkOrder>()
                .HasMany(w => w.Attachments)
                .WithOne(a => a.WorkOrder)
                .HasForeignKey(a => a.WorkOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // WorkOrder -> Asset (Optional)
            modelBuilder.Entity<WorkOrder>()
                .HasOne(w => w.Asset)
                .WithMany()
                .HasForeignKey(w => w.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // WorkOrder -> Location
            modelBuilder.Entity<WorkOrder>()
                .HasOne(w => w.Location)
                .WithMany()
                .HasForeignKey(w => w.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            // WorkOrder -> Priority
            modelBuilder.Entity<WorkOrder>()
                .HasOne(w => w.Priority)
                .WithMany()
                .HasForeignKey(w => w.PriorityId)
                .OnDelete(DeleteBehavior.Restrict);

            // WorkOrder -> Status
            modelBuilder.Entity<WorkOrder>()
                .HasOne(w => w.Status)
                .WithMany()
                .HasForeignKey(w => w.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // WorkOrder Unique Index
            modelBuilder.Entity<WorkOrder>()
                .HasIndex(w => w.WorkOrderNumber)
                .IsUnique();

            // PPM Relationships
            
            // PpmPlan -> ChecklistItems
            modelBuilder.Entity<PpmPlan>()
                .HasMany(p => p.ChecklistItems)
                .WithOne(c => c.PpmPlan)
                .HasForeignKey(c => c.PpmPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            // PpmPlan -> Schedules
            modelBuilder.Entity<PpmPlan>()
                .HasMany(p => p.Schedules)
                .WithOne(s => s.PpmPlan)
                .HasForeignKey(s => s.PpmPlanId)
                .OnDelete(DeleteBehavior.Cascade);

            // PpmPlan -> Asset
            modelBuilder.Entity<PpmPlan>()
                .HasOne(p => p.Asset)
                .WithMany()
                .HasForeignKey(p => p.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            // PpmPlan -> Priority
            modelBuilder.Entity<PpmPlan>()
                .HasOne(p => p.Priority)
                .WithMany()
                .HasForeignKey(p => p.PriorityId)
                .OnDelete(DeleteBehavior.Restrict);

            // PpmSchedule -> WorkOrder
            modelBuilder.Entity<PpmSchedule>()
                .HasOne(s => s.WorkOrder)
                .WithMany()
                .HasForeignKey(s => s.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint Management Relationships
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Location)
                .WithMany()
                .HasForeignKey(c => c.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Asset)
                .WithMany()
                .HasForeignKey(c => c.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.WorkOrder)
                .WithMany()
                .HasForeignKey(c => c.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Priority)
                .WithMany()
                .HasForeignKey(c => c.PriorityId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Complaint>()
                .HasOne(c => c.Status)
                .WithMany()
                .HasForeignKey(c => c.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Complaint>()
                .HasMany(c => c.Comments)
                .WithOne(c => c.Complaint)
                .HasForeignKey(c => c.ComplaintId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Complaint>()
                .HasMany(c => c.Attachments)
                .WithOne(c => c.Complaint)
                .HasForeignKey(c => c.ComplaintId)
                .OnDelete(DeleteBehavior.Restrict);

            // Inventory Management Relationships
            
            // SpareCategory -> SpareParts
            modelBuilder.Entity<SpareCategory>()
                .HasMany(sc => sc.SpareParts)
                .WithOne(sp => sp.SpareCategory)
                .HasForeignKey(sp => sp.SpareCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // SparePart -> InventoryStocks
            modelBuilder.Entity<SparePart>()
                .HasMany(sp => sp.InventoryStocks)
                .WithOne(invStock => invStock.SparePart)
                .HasForeignKey(invStock => invStock.SparePartId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // SparePart -> InventoryTransactions
            modelBuilder.Entity<SparePart>()
                .HasMany(sp => sp.InventoryTransactions)
                .WithOne(trans => trans.SparePart)
                .HasForeignKey(trans => trans.SparePartId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // SparePart -> WorkOrderSpares
            modelBuilder.Entity<SparePart>()
                .HasMany(sp => sp.WorkOrderSpares)
                .WithOne(workSpare => workSpare.SparePart)
                .HasForeignKey(workSpare => workSpare.SparePartId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // InventoryStock -> InventoryTransactions
            modelBuilder.Entity<InventoryStock>()
                .HasMany(invStock => invStock.Transactions)
                .WithOne(trans => trans.InventoryStock)
                .HasForeignKey(trans => trans.InventoryStockId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Location -> InventoryStocks
            modelBuilder.Entity<Location>()
                .HasMany(l => l.InventoryStocks)
                .WithOne(invStock => invStock.Location)
                .HasForeignKey(invStock => invStock.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // WorkOrder -> WorkOrderSpares
            modelBuilder.Entity<WorkOrder>()
                .HasMany(wo => wo.WorkOrderSpares)
                .WithOne(wos => wos.WorkOrder)
                .HasForeignKey(wos => wos.WorkOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Vendor Management Relationships
            
            // Vendor -> Contracts
            modelBuilder.Entity<Vendor>()
                .HasMany(v => v.Contracts)
                .WithOne(c => c.Vendor)
                .HasForeignKey(c => c.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Contract -> ContractAssets
            modelBuilder.Entity<Contract>()
                .HasMany(c => c.ContractAssets)
                .WithOne(ca => ca.Contract)
                .HasForeignKey(ca => ca.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            // Contract -> ContractServiceScopes
            modelBuilder.Entity<Contract>()
                .HasMany(c => c.ContractServiceScopes)
                .WithOne(css => css.Contract)
                .HasForeignKey(css => css.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            // Contract -> ContractDocuments
            modelBuilder.Entity<Contract>()
                .HasMany(c => c.ContractDocuments)
                .WithOne(cd => cd.Contract)
                .HasForeignKey(cd => cd.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            // ContractAsset -> Contract
            modelBuilder.Entity<ContractAsset>()
                .HasOne(ca => ca.Contract)
                .WithMany(c => c.ContractAssets)
                .HasForeignKey(ca => ca.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            // ContractAsset -> Asset
            modelBuilder.Entity<ContractAsset>()
                .HasOne(ca => ca.Asset)
                .WithMany(a => a.ContractAssets)
                .HasForeignKey(ca => ca.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            // ContractServiceScope -> Contract
            modelBuilder.Entity<ContractServiceScope>()
                .HasOne(css => css.Contract)
                .WithMany(c => c.ContractServiceScopes)
                .HasForeignKey(css => css.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            // ContractDocument -> Contract
            modelBuilder.Entity<ContractDocument>()
                .HasOne(cd => cd.Contract)
                .WithMany(c => c.ContractDocuments)
                .HasForeignKey(cd => cd.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            // WorkOrder -> Vendor (for linking vendors to work orders)
            modelBuilder.Entity<WorkOrder>()
                .HasOne(w => w.Vendor)
                .WithMany()
                .HasForeignKey(w => w.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Contract Number Unique Index
            modelBuilder.Entity<Contract>()
                .HasIndex(c => c.ContractNumber)
                .IsUnique();

            // Vendor Code Unique Index
            modelBuilder.Entity<Vendor>()
                .HasIndex(v => v.VendorCode)
                .IsUnique();

            // User and Tenant relationships
            modelBuilder.Entity<User>()
                .HasOne(u => u.Tenant)
                .WithMany(t => t.Users)
                .HasForeignKey(u => u.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tenant>()
                .HasMany(t => t.Assets)
                .WithOne(a => a.Tenant)
                .HasForeignKey(a => a.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Tenant>()
                .HasMany(t => t.WorkOrders)
                .WithOne(w => w.Tenant)
                .HasForeignKey(w => w.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Tenant>()
                .HasMany(t => t.Ppms)
                .WithOne(p => p.Tenant)
                .HasForeignKey(p => p.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Tenant>()
                .HasMany(t => t.Vendors)
                .WithOne(v => v.Tenant)
                .HasForeignKey(v => v.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Tenant>()
                .HasMany(t => t.InventoryStocks)
                .WithOne(i => i.Tenant)
                .HasForeignKey(i => i.TenantId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Predictive Maintenance Relationships
                        
            // Asset -> AssetFailures
            modelBuilder.Entity<Asset>()
                .HasMany(a => a.Failures)
                .WithOne(f => f.Asset)
                .HasForeignKey(f => f.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // WorkOrder -> AssetFailures
            modelBuilder.Entity<WorkOrder>()
                .HasMany(wo => wo.Failures)
                .WithOne(f => f.WorkOrder)
                .HasForeignKey(f => f.WorkOrderId)
                .OnDelete(DeleteBehavior.SetNull);
            
            // Asset -> AssetConditionReadings
            modelBuilder.Entity<Asset>()
                .HasMany(a => a.ConditionReadings)
                .WithOne(cr => cr.Asset)
                .HasForeignKey(cr => cr.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Asset -> AssetPredictiveSignals
            modelBuilder.Entity<Asset>()
                .HasMany(a => a.PredictiveSignals)
                .WithOne(ps => ps.Asset)
                .HasForeignKey(ps => ps.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Asset -> Alerts
            modelBuilder.Entity<Asset>()
                .HasMany(a => a.Alerts)
                .WithOne(al => al.Asset)
                .HasForeignKey(al => al.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        entry.Entity.IsDeleted = false;
                        
                        // Set TenantId for tenant-aware entities
                        if (entry.Entity is ITenantAwareEntity tenantAwareEntity)
                        {
                            tenantAwareEntity.TenantId = _tenantContextService.TenantId ?? 0;
                        }
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        break;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}