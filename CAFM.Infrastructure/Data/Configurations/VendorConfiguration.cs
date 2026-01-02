using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CAFM.Domain.Entities;

namespace CAFM.Infrastructure.Data.Configurations
{
    public class VendorConfiguration : IEntityTypeConfiguration<Vendor>
    {
        public void Configure(EntityTypeBuilder<Vendor> builder)
        {
            // Configure table name
            builder.ToTable("Vendors");

            // Configure properties
            builder.Property(v => v.VendorCode)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(v => v.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(v => v.ContactPerson)
                .HasMaxLength(100);

            builder.Property(v => v.Phone)
                .HasMaxLength(20);

            builder.Property(v => v.Email)
                .HasMaxLength(100);

            builder.Property(v => v.Address)
                .HasMaxLength(500);

            // Configure unique index for VendorCode
            builder.HasIndex(v => v.VendorCode)
                .IsUnique();

            // Configure relationships
            builder.HasMany(v => v.Contracts)
                .WithOne(c => c.Vendor)
                .HasForeignKey(c => c.VendorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}