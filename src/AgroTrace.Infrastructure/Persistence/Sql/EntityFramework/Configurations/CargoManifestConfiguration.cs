using AgroTrace.Domain.Aggregates.CargoManifests;
using AgroTrace.Domain.Aggregates.CargoManifests.Entities;
using AgroTrace.Domain.Aggregates.DestinationPlants;
using AgroTrace.Domain.Aggregates.Drivers;
using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Aggregates.Sensors;
using AgroTrace.Domain.Aggregates.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations;

public sealed class CargoManifestConfiguration : IEntityTypeConfiguration<CargoManifest>
{
    public void Configure(EntityTypeBuilder<CargoManifest> builder)
    {
        builder.ToTable("CargoManifests", "GestionLogistica");
        builder.HasKey(manifest => manifest.Id);

        builder.Property(manifest => manifest.ScheduledDeparture)
            .IsRequired();

        builder.Property(manifest => manifest.TotalShippedWeight)
            .IsRequired()
            .HasPrecision(18, 3);

        builder.Property(manifest => manifest.TotalShippedCrates)
            .IsRequired();

        builder.Property(manifest => manifest.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(manifest => manifest.ColdChainStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(manifest => manifest.Observations)
            .HasMaxLength(200);

        builder.Property(manifest => manifest.FarmId)
            .IsRequired();

        builder.Property(manifest => manifest.VehicleId)
            .IsRequired();

        builder.Property(manifest => manifest.DriverId)
            .IsRequired();

        builder.Property(manifest => manifest.DestinationPlantId)
            .IsRequired();

        builder.Property(manifest => manifest.HarvestOrderIds)
            .HasField("_harvestOrderIds")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .IsRequired();

        builder.OwnsOne(manifest => manifest.Code, code =>
        {
            code.Property(c => c.Value)
                .HasColumnName("Code")
                .IsRequired()
                .HasMaxLength(50);

            code.HasIndex(c => c.Value)
                .IsUnique();

            code.Property(c => c.ScheduledDeparture)
                .HasColumnName("CodeScheduledDeparture")
                .IsRequired();
        });

        builder.OwnsOne(manifest => manifest.TemperatureRange, temperatureRange =>
        {
            temperatureRange.Property(range => range.MinCelsius)
                .HasColumnName("MinTemperatureCelsius")
                .IsRequired()
                .HasPrecision(18, 2);

            temperatureRange.Property(range => range.MaxCelsius)
                .HasColumnName("MaxTemperatureCelsius")
                .IsRequired()
                .HasPrecision(18, 2);
        });

        builder.OwnsMany(manifest => manifest.Telemetries, telemetries =>
        {
            telemetries.ToTable("Telemetries", "GestionLogistica");
            telemetries.HasKey(telemetry => telemetry.Id);
            telemetries.Property(telemetry => telemetry.Id).ValueGeneratedNever();
            telemetries.Property(telemetry => telemetry.TemperatureCelsius)
                .IsRequired()
                .HasPrecision(18, 2);
            telemetries.Property(telemetry => telemetry.RelativeHumidity)
                .IsRequired()
                .HasPrecision(18, 2);
            telemetries.Property(telemetry => telemetry.TimeInfo).IsRequired();
            telemetries.Property(telemetry => telemetry.CargoManifestId).IsRequired();
            telemetries.Property(telemetry => telemetry.SensorId).IsRequired();
            telemetries.WithOwner().HasForeignKey("CargoManifestId");
            telemetries.HasOne<Sensor>()
                .WithMany()
                .HasForeignKey(telemetry => telemetry.SensorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Navigation(manifest => manifest.Telemetries)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne<Farm>()
            .WithMany()
            .HasForeignKey(manifest => manifest.FarmId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Vehicle>()
            .WithMany()
            .HasForeignKey(manifest => manifest.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Driver>()
            .WithMany()
            .HasForeignKey(manifest => manifest.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<DestinationPlant>()
            .WithMany()
            .HasForeignKey(manifest => manifest.DestinationPlantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
