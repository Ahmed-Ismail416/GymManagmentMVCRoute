using GymManagment.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Data.Configurations
{
    public class GymUserConfig<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(u => u.Email).HasColumnType("varchar").HasMaxLength(100);
            builder.HasIndex(u => u.Email).IsUnique();

            builder.Property(u => u.Phone).HasMaxLength(11).IsRequired();
            builder.HasIndex(u => u.Phone).IsUnique();

            builder.ToTable(t => t.HasCheckConstraint(
            "CK_GymUser_Phone",
            "[Phone] LIKE '010%' OR [Phone] LIKE '011%' " +
            "OR [Phone] LIKE '012%' OR [Phone] LIKE '015%'"));

            builder.OwnsOne(ow => ow.Address, a =>
            {
                a.Property(p => p.Street).HasColumnName("Street").HasColumnType("varchar").HasMaxLength(30);
                a.Property(p => p.City).HasColumnName("City").HasColumnType("varchar").HasMaxLength(30);
            });
        }
    }
}
