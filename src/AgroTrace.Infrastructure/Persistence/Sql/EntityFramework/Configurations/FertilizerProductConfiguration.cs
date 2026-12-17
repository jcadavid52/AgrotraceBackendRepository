using AgroTrace.Domain.Aggregates.FertilizerProducts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations
{
    public class FertilizerProductConfiguration : IEntityTypeConfiguration<FertilizerProduct>
    {
        public void Configure(EntityTypeBuilder<FertilizerProduct> builder)
        {
            builder.ToTable("FertilizerProducts", "GestionFinca");
            builder.HasKey(product => product.Id);

            builder.Property(product => product.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(product => product.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasIndex(product => product.Name)
                .IsUnique();
        }
    }
}
