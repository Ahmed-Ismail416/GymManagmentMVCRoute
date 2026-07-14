using GymManagment.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.Data.Configurations
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(p => p.CategoryName)
                    .HasColumnType("varchar")
                    .HasMaxLength(100);
            builder.Property(p => p.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");
            builder.HasData(
                    new Category { Id = 1, CategoryName = "Cardio" },
                    new Category { Id = 2, CategoryName = "Strength" },
                    new Category { Id = 3, CategoryName = "Yoga" },
                    new Category { Id = 4, CategoryName = "Boxing" },
                    new Category { Id = 5, CategoryName = "CrossFit" });

        }
    }
}
