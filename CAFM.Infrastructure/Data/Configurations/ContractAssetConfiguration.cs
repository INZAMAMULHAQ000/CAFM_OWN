using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CAFM.Domain.Entities;

namespace CAFM.Infrastructure.Data.Configurations
{
    public class ContractAssetConfiguration : IEntityTypeConfiguration<ContractAsset>
    {
        public void Configure(EntityTypeBuilder<ContractAsset> builder)
        {
            // Configure table name
            builder.ToTable("ContractAssets");

            // Configure relationships
            builder.HasOne(ca => ca.Contract)
                .WithMany(c => c.ContractAssets)
                .HasForeignKey(ca => ca.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ca => ca.Asset)
                .WithMany(a => a.ContractAssets)
                .HasForeignKey(ca => ca.AssetId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure unique constraint: An Asset can be covered by only ONE active AMC at a time
            // This will be handled with a unique index on AssetId for active contracts
            // For now, we'll set up a composite unique index to prevent duplicate Contract-Asset pairs
            builder.HasIndex(ca => new { ca.ContractId, ca.AssetId })
                .IsUnique();
        }
    }
}