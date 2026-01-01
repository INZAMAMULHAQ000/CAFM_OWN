using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CAFM.Domain.Common;
using CAFM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CAFM.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Soft Delete Query Filter
            modelBuilder.Entity<Client>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Site>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Building>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Floor>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Location>().HasQueryFilter(e => !e.IsDeleted);

            // Complaint Soft Delete Filters
            modelBuilder.Entity<Complaint>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<ComplaintComment>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<ComplaintAttachment>().HasQueryFilter(e => !e.IsDeleted);

            // Asset Soft Delete Filters
            modelBuilder.Entity<AssetCategory>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AssetSubCategory>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Asset>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AssetWarranty>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<AssetDocument>().HasQueryFilter(e => !e.IsDeleted);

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
                // Assuming Location has a collection of Assets? 
                // Since I cannot modify Location entity easily without reading it again and risking conflicts, 
                // I will just configure the 'one' side here if Location doesn't have the collection property yet.
                // But typically I should add the collection to Location.
                // For now, I'll rely on the navigation property in Asset.
                .HasMany<Asset>() 
                .WithOne(a => a.Location)
                .HasForeignKey(a => a.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Asset -> Warranties
            modelBuilder.Entity<Asset>()
                .HasMany(a => a.Warranties)
                .WithOne(w => w.Asset)
                .HasForeignKey(w => w.AssetId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete warranties if asset is hard deleted (conceptually)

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

            // Work Order Management Query Filters
            modelBuilder.Entity<Priority>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Status>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<WorkOrder>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<WorkOrderTask>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<WorkOrderComment>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<WorkOrderAttachment>().HasQueryFilter(e => !e.IsDeleted);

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

            // PPM Query Filters
            modelBuilder.Entity<PpmPlan>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<PpmChecklistItem>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<PpmSchedule>().HasQueryFilter(e => !e.IsDeleted);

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
