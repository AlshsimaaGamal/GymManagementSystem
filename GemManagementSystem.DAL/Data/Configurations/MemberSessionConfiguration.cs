using GymManagementSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.DAL.Data.Configurations
{
    internal class MemberSessionConfiguration : IEntityTypeConfiguration<MemberSession>
    {
        public void Configure(EntityTypeBuilder<MemberSession> builder)
        {
            builder.ToTable("MemberSessions");
            builder.Ignore(x => x.Id);
            builder.HasKey(ms => new { ms.MemberId, ms.SessionId });

            builder.Property(ms => ms.IsAttended)
                .IsRequired();

            builder.Property(ms => ms.CreatedAt)
                .HasColumnName("BookingDate")
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(ms => ms.Member)
                .WithMany(m => m.MemberSessions)
                .HasForeignKey(ms => ms.MemberId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasOne(ms => ms.Session)
                .WithMany(s => s.MemberSessions)
                .HasForeignKey(ms => ms.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
