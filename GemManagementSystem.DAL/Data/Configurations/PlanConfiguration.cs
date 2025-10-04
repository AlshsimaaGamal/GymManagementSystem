using GymManagementSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.DAL.Data.Configurations
{
    internal class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable("Plans");
            builder.HasKey(p => p.Id);


            builder.Property(p => p.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(p => p.Description)
                   .HasColumnType("varchar")
                   .HasMaxLength(500)
                   .IsRequired();

            builder.Property(p => p.Price)
                    .HasPrecision(10, 2)
                   .IsRequired();

            builder.Property(p => p.DurationDays)
                   .IsRequired();

            builder.Property(p => p.IsActive)
                     .IsRequired();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("DurationDaysCheck", "DurationDays Between 1 and 365");
            });
        }
    }
}
