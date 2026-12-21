using AgroTrace.Domain.Aggregates.Drivers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations;

public sealed class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.ToTable("Drivers", "GestionLogistica");
        builder.HasKey(driver => driver.Id);

        builder.Property(driver => driver.Name)
            .IsRequired()
            .HasMaxLength(150);
    }
}
