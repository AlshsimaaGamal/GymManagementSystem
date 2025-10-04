using GymManagementSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.DAL.Data.Configurations
{
    internal class HealthRecordConfiguration : IEntityTypeConfiguration<HealthRecord>
    {
        public void Configure(EntityTypeBuilder<HealthRecord> builder)
        {
            builder.ToTable("Members");
            builder.Ignore(x => x.CreatedAt);

            builder.Property(hr => hr.Height)
                    .HasPrecision(10, 2)
                   .IsRequired();

            builder.Property(hr => hr.Weight)
                    .HasPrecision(10, 2)
                   .IsRequired();

            builder.Property(hr => hr.BloodType)
                    .HasMaxLength(200)
                    .IsRequired();

            builder.Property(hr => hr.Note)
                    .HasMaxLength(1000)
                    .IsRequired();

            builder.HasOne(hr => hr.Member)
                     .WithOne(m => m.HealthRecord)
                     .HasForeignKey<HealthRecord>(hr => hr.Id)
                     .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
