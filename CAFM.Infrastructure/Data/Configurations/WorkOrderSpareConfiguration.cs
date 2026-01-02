using CAFM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CAFM.Infrastructure.Data.Configurations
{
    public class WorkOrderSpareConfiguration : IEntityTypeConfiguration<WorkOrderSpare>
    {
        public void Configure(EntityTypeBuilder<WorkOrderSpare> builder)
        {
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.WorkOrderId)
                .IsRequired();
                
            builder.Property(e => e.SparePartId)
                .IsRequired();
                
            builder.Property(e => e.QuantityUsed)
                .IsRequired();
                
            builder.HasOne(e => e.WorkOrder)
                .WithMany(e => e.WorkOrderSpares)
                .HasForeignKey(e => e.WorkOrderId)
                .OnDelete(DeleteBehavior.Cascade);
                
            builder.HasOne(e => e.SparePart)
                .WithMany(e => e.WorkOrderSpares)
                .HasForeignKey(e => e.SparePartId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}