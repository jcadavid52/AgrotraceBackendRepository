using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Aggregates.Operators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Configurations
{
    public class OperatorConfiguration : IEntityTypeConfiguration<Operator>
    {
        public void Configure(EntityTypeBuilder<Operator> builder)
        {
            builder.ToTable("Operators", "GestionCosecha");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(s => s.Active)
                .IsRequired();

            builder.HasOne<Gang>()
                .WithMany()
                .HasForeignKey(o => o.GangId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
