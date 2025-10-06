using GymManagementSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.DAL.Data.Configurations
{
    internal class MemberPlanConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Ignore(mp => mp.Id);
            builder.Ignore(mp => mp.CreatedAt);

            builder.ToTable("MemberShips");
            builder.HasKey(mp => new { mp.MemberId, mp.PlanId });

            builder.Property(mp => mp.StartDate)
                .IsRequired();

            builder.Property(mp => mp.EndDate)
                .IsRequired();

            builder.HasOne(mp => mp.Member)
                .WithMany(m => m.MemberShips)
                .HasForeignKey(mp => mp.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(mp => mp.Plan)
                .WithMany(p => p.MemberShips)
                .HasForeignKey(mp => mp.PlanId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CheckData", "EndDate > StartDate");
            });
        }
    }
}
