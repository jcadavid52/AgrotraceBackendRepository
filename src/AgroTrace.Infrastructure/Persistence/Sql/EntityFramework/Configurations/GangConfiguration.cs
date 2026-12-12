using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Aggregates.Gangs.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations
{
    public class GangConfiguration : IEntityTypeConfiguration<Gang>
    {
        public void Configure(EntityTypeBuilder<Gang> builder)
        {
            builder.ToTable("Gangs", "GestionCosecha");
            builder.HasKey(gang => gang.Id);

            builder.Property(g => g.Code)
                .IsRequired()
                .HasMaxLength(50);
            builder.HasIndex(g => g.Code).IsUnique();

            builder.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(g => g.Active)
                .IsRequired();

            builder.Property(g => g.FarmId)
                .IsRequired();

            builder.Property(g => g.SupervisorId)
                .IsRequired();

            builder
                .HasOne(g => g.Supervisor)
                .WithOne(s => s.Gang)
                .HasForeignKey<Gang>(g => g.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(g => g.Farm)
                .WithMany(farm => farm.Gangs)
                .HasForeignKey(g => g.FarmId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
