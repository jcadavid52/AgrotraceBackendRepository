using AgroTrace.Domain.Aggregates.Farms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations;

public sealed class FarmConfiguration : IEntityTypeConfiguration<Farm>
{
    public void Configure(EntityTypeBuilder<Farm> builder)
    {
        builder.ToTable("Farms", "GestionFinca");
        builder.HasKey(farm => farm.Id);
        builder.Property(farm => farm.Name).HasMaxLength(200).IsRequired();
        builder.Property(farm => farm.Code).HasMaxLength(50).IsRequired();
        builder.HasIndex(farm => new { farm.Name, farm.Code }).IsUnique();

        builder.OwnsOne(farm => farm.Location, location =>
        {
            location.Property(l => l.Latitude).IsRequired();
            location.Property(l => l.Longitude).IsRequired();
            location.Property(l => l.Altitude);
            location.Property(l => l.Description).HasMaxLength(500).IsRequired();
        });

        //relaciones
        builder.HasMany(farm => farm.Plots)
            .WithOne(plot => plot.Farm)
            .HasForeignKey(plot => plot.FarmId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
