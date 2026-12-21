using AgroTrace.Domain.Aggregates.DestinationPlants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations;

public sealed class DestinationPlantConfiguration : IEntityTypeConfiguration<DestinationPlant>
{
    public void Configure(EntityTypeBuilder<DestinationPlant> builder)
    {
        builder.ToTable("DestinationPlants", "GestionLogistica");
        builder.HasKey(plant => plant.Id);

        builder.Property(plant => plant.Name)
            .IsRequired()
            .HasMaxLength(150);
    }
}
