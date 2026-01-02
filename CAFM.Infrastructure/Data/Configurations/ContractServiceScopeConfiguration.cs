using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CAFM.Domain.Entities;

namespace CAFM.Infrastructure.Data.Configurations
{
    public class ContractServiceScopeConfiguration : IEntityTypeConfiguration<ContractServiceScope>
    {
        public void Configure(EntityTypeBuilder<ContractServiceScope> builder)
        {
            // Configure table name
            builder.ToTable("ContractServiceScopes");

            // Configure properties
            builder.Property(css => css.Description)
                .HasMaxLength(1000)
                .IsRequired();

            // Configure relationships
            builder.HasOne(css => css.Contract)
                .WithMany(c => c.ContractServiceScopes)
                .HasForeignKey(css => css.ContractId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}