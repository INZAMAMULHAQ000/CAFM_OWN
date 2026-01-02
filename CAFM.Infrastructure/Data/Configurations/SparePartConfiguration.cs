using CAFM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CAFM.Infrastructure.Data.Configurations
{
    public class SparePartConfiguration : IEntityTypeConfiguration<SparePart>
    {
        public void Configure(EntityTypeBuilder<SparePart> builder)
        {
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.SpareCategoryId)
                .IsRequired();
                
            builder.Property(e => e.PartCode)
                .IsRequired()
                .HasMaxLength(100);
                
            builder.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);
                
            builder.Property(e => e.Description)
                .HasMaxLength(500);
                
            builder.Property(e => e.Unit)
                .IsRequired();
                
            builder.HasIndex(e => e.PartCode)
                .IsUnique();
                
            builder.HasOne(e => e.SpareCategory)
                .WithMany(e => e.SpareParts)
                .HasForeignKey(e => e.SpareCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
                
            builder.HasMany(e => e.InventoryStocks)
                .WithOne(e => e.SparePart)
                .HasForeignKey(e => e.SparePartId)
                .OnDelete(DeleteBehavior.Cascade);
                
            builder.HasMany(e => e.InventoryTransactions)
                .WithOne(e => e.SparePart)
                .HasForeignKey(e => e.SparePartId)
                .OnDelete(DeleteBehavior.Cascade);
                
            builder.HasMany(e => e.WorkOrderSpares)
                .WithOne(e => e.SparePart)
                .HasForeignKey(e => e.SparePartId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}