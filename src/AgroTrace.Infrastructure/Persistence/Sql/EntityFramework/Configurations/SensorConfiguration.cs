using AgroTrace.Domain.Aggregates.Sensors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations;

public sealed class SensorConfiguration : IEntityTypeConfiguration<Sensor>
{
    public void Configure(EntityTypeBuilder<Sensor> builder)
    {
        builder.ToTable("Sensors", "GestionLogistica");
        builder.HasKey(sensor => sensor.Id);
        builder.Property(sensor => sensor.Id)
            .HasMaxLength(100)
            .ValueGeneratedNever();

        builder.Property(sensor => sensor.Name)
            .IsRequired()
            .HasMaxLength(150);
    }
}
