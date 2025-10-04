using GymManagementSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.DAL.Data.Configurations
{
    internal class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.Name)
                .HasColumnType("nvarchar")
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(u => u.Email)
                .HasColumnType("nvarchar")
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(u => u.Phone)
                .HasColumnType("nvarchar")
                   .HasMaxLength(11)
                   .IsRequired();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("ValidEmailCheck", "Email Like '_%@_%'");
                tb.HasCheckConstraint("ValidPhoneCheck", "Phone LIKE '01%' AND Phone NOT LIKE '%[^0-9]%' AND LEN(Phone) = 11");
            });

            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.Phone).IsUnique();


            builder.OwnsOne(x => x.Address, AddressBuilder =>
            {
                AddressBuilder.Property(a => a.Street)
                    .HasColumnType("varchar")
                    .HasColumnName("Street")
                    .HasMaxLength(200)
                    .IsRequired();

                AddressBuilder.Property(a => a.City)
                    .HasColumnType("varchar")
                    .HasColumnName("City")
                    .HasMaxLength(200)
                    .IsRequired();


                AddressBuilder.Property(a => a.BuildingNumber)
                        .HasColumnName("BuildingNumber")
                        .IsRequired();
            });
        }
    }
}
