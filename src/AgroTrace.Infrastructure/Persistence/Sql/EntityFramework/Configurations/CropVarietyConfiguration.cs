using AgroTrace.Domain.Aggregates.CropsVarieties;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations
{
    public class CropVarietyConfiguration : IEntityTypeConfiguration<CropVariety>
    {
        public void Configure(EntityTypeBuilder<CropVariety> builder)
        {
            builder.ToTable("CropVarieties", "GestionFinca");
            builder.HasKey(cv => cv.Id);
            builder.Property(cv => cv.Name).IsRequired();
            builder.Property(cv => cv.Name).HasMaxLength(80);
            builder.HasIndex(cv => new { cv.Name }).IsUnique();

            //relaciones
            builder.HasMany(cv => cv.Plots)
                .WithOne(plot => plot.CropVariety)
                .HasForeignKey(plot => plot.CropVarietyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
