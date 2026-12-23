using AgroTrace.Domain.Aggregates.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations;

public sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles", "GestionLogistica");
        builder.HasKey(vehicle => vehicle.Id);

        builder.Property(vehicle => vehicle.SensorId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(vehicle => vehicle.LicensePlate)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(vehicle => vehicle.Name)
            .IsRequired()
            .HasMaxLength(150);
    }
}
