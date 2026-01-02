using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CAFM.Domain.Entities;

namespace CAFM.Infrastructure.Data.Configurations
{
    public class ContractConfiguration : IEntityTypeConfiguration<Contract>
    {
        public void Configure(EntityTypeBuilder<Contract> builder)
        {
            // Configure table name
            builder.ToTable("Contracts");

            // Configure properties
            builder.Property(c => c.ContractNumber)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(c => c.ContractType)
                .IsRequired();

            builder.Property(c => c.StartDate)
                .IsRequired();

            builder.Property(c => c.EndDate)
                .IsRequired();

            builder.Property(c => c.CoverageDetails)
                .HasMaxLength(1000);

            builder.Property(c => c.ContractValue)
                .HasColumnType("decimal(18,2)");

            // Configure unique index for ContractNumber
            builder.HasIndex(c => c.ContractNumber)
                .IsUnique();

            // Configure relationship constraints
            builder.HasOne(c => c.Vendor)
                .WithMany(v => v.Contracts)
                .HasForeignKey(c => c.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure relationships
            builder.HasMany(c => c.ContractAssets)
                .WithOne(ca => ca.Contract)
                .HasForeignKey(ca => ca.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.ContractServiceScopes)
                .WithOne(css => css.Contract)
                .HasForeignKey(css => css.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.ContractDocuments)
                .WithOne(cd => cd.Contract)
                .HasForeignKey(cd => cd.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure validation: EndDate must be >= StartDate
            builder.HasCheckConstraint("CK_Contract_EndDate_GreaterThan_StartDate", 
                "EndDate >= StartDate");
        }
    }
}