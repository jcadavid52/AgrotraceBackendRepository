using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Aggregates.Gangs;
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

            // Supervisor: entidad del agregado, no tiene DbSet ni repositorio propio.
            builder.OwnsOne(g => g.Supervisor, supervisor =>
            {
                supervisor.ToTable("GangSupervisors", "GestionCosecha");
                supervisor.HasKey(s => s.Id);
                supervisor.Property(s => s.Id).ValueGeneratedNever();
                supervisor.Property(s => s.Name).IsRequired().HasMaxLength(150);
                supervisor.Property(s => s.Active).IsRequired();
            });

            // Operarios: entidades del agregado, cargadas con la cuadrilla.
            builder.OwnsMany(g => g.Operators, operators =>
            {
                operators.ToTable("GangOperators", "GestionCosecha");
                operators.HasKey(o => o.Id);
                operators.Property(o => o.Id).ValueGeneratedNever();
                operators.Property(o => o.Name).IsRequired().HasMaxLength(150);
                operators.Property(o => o.Active).IsRequired();
                operators.WithOwner().HasForeignKey("GangId");
            });

            builder.HasOne<Farm>()
                .WithMany()
                .HasForeignKey(g => g.FarmId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
