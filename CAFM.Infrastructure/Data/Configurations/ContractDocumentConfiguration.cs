using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CAFM.Domain.Entities;

namespace CAFM.Infrastructure.Data.Configurations
{
    public class ContractDocumentConfiguration : IEntityTypeConfiguration<ContractDocument>
    {
        public void Configure(EntityTypeBuilder<ContractDocument> builder)
        {
            // Configure table name
            builder.ToTable("ContractDocuments");

            // Configure properties
            builder.Property(cd => cd.FileName)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(cd => cd.FileUrl)
                .HasMaxLength(500)
                .IsRequired();

            // Configure relationships
            builder.HasOne(cd => cd.Contract)
                .WithMany(c => c.ContractDocuments)
                .HasForeignKey(cd => cd.ContractId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}