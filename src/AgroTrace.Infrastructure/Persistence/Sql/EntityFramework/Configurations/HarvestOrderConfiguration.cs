using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Aggregates.Plots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations
{
    public class HarvestOrderConfiguration : IEntityTypeConfiguration<HarvestOrder>
    {
        public void Configure(EntityTypeBuilder<HarvestOrder> builder)
        {
            builder.ToTable("HarvestOrders", "GestionCosecha");

            builder.HasKey(h => h.Id);

            builder.Property(h => h.DateTimeStart)
                .IsRequired();

            builder.Property(h => h.CumulativeKilograms)
                .HasPrecision(18, 3);

            builder.Property(h => h.EstimatedGoalKilograms)
                .IsRequired()
                .HasPrecision(18, 3);

            builder.Property(h => h.Observations)
                .HasMaxLength(1000);

            builder.Property(h => h.CutType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(h => h.PlotId)
                .IsRequired();

            builder.Property(h => h.GangId)
                .IsRequired();

            builder
                .HasOne<Plot>()
                .WithMany()
                .HasForeignKey(h => h.PlotId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne<Gang>()
                .WithMany()
                .HasForeignKey(h => h.GangId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.OwnsMany(h => h.HarvestCollections, collections =>
            {
                collections.ToTable("HarvestCollections", "GestionCosecha");
                collections.HasKey(c => c.Id);
                collections.Property(c => c.Id).ValueGeneratedNever();
                collections.Property(c => c.WeightKilograms).IsRequired().HasPrecision(18, 3);
                collections.Property(c => c.QuantityCrates).IsRequired();
                collections.Property(c => c.OperatorId).IsRequired();
                collections.Property(c => c.DateTimeCollection).IsRequired();
                collections.WithOwner().HasForeignKey("HarvestOrderId");
            });

            builder.Navigation(h => h.HarvestCollections).UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
