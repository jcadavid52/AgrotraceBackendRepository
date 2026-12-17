using AgroTrace.Domain.Aggregates.CropsVarieties;
using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Aggregates.Plots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations
{
    public class PlotConfiguration : IEntityTypeConfiguration<Plot>
    {
        public void Configure(EntityTypeBuilder<Plot> builder)
        {
            builder.ToTable("Plots", "GestionFinca");
            builder.HasKey(plot => plot.Id);

            //requeridos
            builder.Property(plot => plot.Code).IsRequired().HasMaxLength(50);
            builder.HasIndex(plot => plot.Code).IsUnique();
            builder.Property(plot => plot.Hectares).IsRequired().HasPrecision(18, 4);
            builder.Property(plot => plot.OperativeStatus).IsRequired().HasConversion<string>().HasMaxLength(50);
            builder.Property(plot => plot.FarmId).IsRequired();
            builder.Property(plot => plot.CropVarietyId).IsRequired();

            //relaciones
            builder.HasOne<Farm>()
                .WithMany()
                .HasForeignKey(plot => plot.FarmId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<CropVariety>()
                .WithMany()
                .HasForeignKey(plot => plot.CropVarietyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
