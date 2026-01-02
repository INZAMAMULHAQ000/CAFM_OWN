using CAFM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CAFM.Infrastructure.Data.Configurations
{
    public class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
    {
        public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
        {
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.SparePartId)
                .IsRequired();
                
            builder.Property(e => e.InventoryStockId)
                .IsRequired();
                
            builder.Property(e => e.TransactionType)
                .IsRequired();
                
            builder.Property(e => e.Quantity)
                .IsRequired();
                
            builder.Property(e => e.ReferenceType)
                .IsRequired();
                
            builder.Property(e => e.TransactionDate)
                .IsRequired();
                
            builder.HasOne(e => e.SparePart)
                .WithMany(e => e.InventoryTransactions)
                .HasForeignKey(e => e.SparePartId)
                .OnDelete(DeleteBehavior.Restrict);
                
            builder.HasOne(e => e.InventoryStock)
                .WithMany(e => e.Transactions)
                .HasForeignKey(e => e.InventoryStockId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}