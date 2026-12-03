using AgroTrace.Domain.Samples;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

// SAMPLE: configuración del ejemplo. Eliminar junto con el feature de ejemplo.
namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations;

public sealed class SampleItemConfiguration : IEntityTypeConfiguration<SampleItem>
{
    public void Configure(EntityTypeBuilder<SampleItem> builder)
    {
        builder.ToTable("SampleItems");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Name).HasMaxLength(200).IsRequired();
        builder.Property(item => item.Version).IsConcurrencyToken();
        builder.HasQueryFilter(item => !item.IsDeleted);
    }
}
