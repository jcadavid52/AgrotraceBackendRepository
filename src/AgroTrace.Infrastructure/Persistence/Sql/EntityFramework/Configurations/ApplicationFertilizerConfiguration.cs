using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Aggregates.Plots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations
{
    public class ApplicationFertilizerConfiguration : IEntityTypeConfiguration<ApplicationFertilizer>
    {
        public void Configure(EntityTypeBuilder<ApplicationFertilizer> builder)
        {
            builder.ToTable("ApplicationsFertilizers", "GestionFinca");
            builder.HasKey(application => application.Id);

            builder.Property(application => application.Dose)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(application => application.DateTimeStartApplyAt)
                .IsRequired();

            builder.Property(application => application.DateTimeFinishGracePeriod)
                .IsRequired();

            builder.Property(application => application.DaysGracePeriod)
                .IsRequired();

            builder.Property(application => application.Observation)
                .HasMaxLength(500);

            builder.Property(application => application.PlotId)
                .IsRequired();

            builder.Property(application => application.FertilizerProductId)
                .IsRequired();

            builder.HasOne(application => application.Plot)
                .WithMany(plot => plot.ApplicationFertilizers)
                .HasForeignKey(application => application.PlotId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(application => application.FertilizerProduct)
                .WithMany(product => product.ApplicationsFertilizers)
                .HasForeignKey(application => application.FertilizerProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
