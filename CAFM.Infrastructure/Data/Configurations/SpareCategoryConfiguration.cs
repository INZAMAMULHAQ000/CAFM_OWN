using CAFM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CAFM.Infrastructure.Data.Configurations
{
    public class SpareCategoryConfiguration : IEntityTypeConfiguration<SpareCategory>
    {
        public void Configure(EntityTypeBuilder<SpareCategory> builder)
        {
            builder.HasKey(e => e.Id);
            
            builder.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);
                
            builder.Property(e => e.Code)
                .IsRequired()
                .HasMaxLength(50);
                
            builder.Property(e => e.Description)
                .HasMaxLength(500);
                
            builder.HasIndex(e => e.Code)
                .IsUnique();
                
            builder.HasMany(e => e.SpareParts)
                .WithOne(e => e.SpareCategory)
                .HasForeignKey(e => e.SpareCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}