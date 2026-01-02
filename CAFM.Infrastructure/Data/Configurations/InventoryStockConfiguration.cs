using CAFM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CAFM.Infrastructure.Data.Configurations
{
    public class InventoryStockConfiguration : IEntityTypeConfiguration<InventoryStock>
    {
        public void Configure(EntityTypeBuilder<InventoryStock> builder)
        {
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.SparePartId)
                .IsRequired();
                
            builder.Property(e => e.LocationId)
                .IsRequired();
                
            builder.Property(e => e.QuantityOnHand)
                .IsRequired();
                
            builder.Property(e => e.LastUpdatedAt)
                .IsRequired();
                
            builder.HasOne(e => e.SparePart)
                .WithMany(e => e.InventoryStocks)
                .HasForeignKey(e => e.SparePartId)
                .OnDelete(DeleteBehavior.Cascade);
                
            builder.HasOne(e => e.Location)
                .WithMany(e => e.InventoryStocks)
                .HasForeignKey(e => e.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
                
            builder.HasMany(e => e.Transactions)
                .WithOne(e => e.InventoryStock)
                .HasForeignKey(e => e.InventoryStockId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}