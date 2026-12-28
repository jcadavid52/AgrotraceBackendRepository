using AgroTrace.Domain.Aggregates.CargoManifests;
using AgroTrace.Domain.Aggregates.Sensors;
using AgroTrace.Domain.Aggregates.Telemetries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations;

public sealed class TelemetryConfiguration : IEntityTypeConfiguration<Telemetry>
{
    public void Configure(EntityTypeBuilder<Telemetry> builder)
    {
        builder.ToTable("Telemetries", "GestionLogistica");
        builder.HasKey(telemetry => telemetry.Id);

        builder.Property(telemetry => telemetry.TemperatureCelsius)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(telemetry => telemetry.RelativeHumidity)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(telemetry => telemetry.TimeInfo)
            .IsRequired();

        builder.Property(telemetry => telemetry.CargoManifestId)
            .IsRequired();

        builder.Property(telemetry => telemetry.SensorId)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne<CargoManifest>()
            .WithMany()
            .HasForeignKey(telemetry => telemetry.CargoManifestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Sensor>()
            .WithMany()
            .HasForeignKey(telemetry => telemetry.SensorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
