using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LLS.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LLS.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration <User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(s => s.UserId);
            builder.Property(s => s.UserId).HasColumnName("user_id").HasColumnType("int").ValueGeneratedOnAdd();
            builder.Property(s => s.FirstName).HasColumnName("F_name").HasColumnType("VARCHAR").HasMaxLength(15);
            builder.Property(s => s.LastName).HasColumnName("L_name").HasColumnType("VARCHAR").HasMaxLength(15);
            builder.Property(s => s.Email).HasColumnName("email").HasColumnType("VARCHAR").HasMaxLength(30);
            builder.HasIndex(u => u.Email).IsUnique();

            builder.HasData(
                new User { UserId = 1, FirstName = "Essam", LastName = "Shaltout", Email = "essam@student.com" },
                new User { UserId = 2, FirstName = "John", LastName = "Doe", Email = "john@instructor.com" }
                );

        }
    }
}
