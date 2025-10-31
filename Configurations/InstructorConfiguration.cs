using LLS.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace LLS.Configurations
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.ToTable("Instructors");
            builder.HasKey(i => i.InstructorId);
            builder.Property(i => i.InstructorId).HasColumnName("instructor_id").HasColumnType("int").ValueGeneratedOnAdd();
            builder.Property(i => i.Salary).HasColumnName("salary").HasColumnType("int");
            builder.Property(i => i.DepartmentId).HasColumnName("department_id").HasColumnType("int");
            builder.Property(i => i.UserId).HasColumnName("user_id").HasColumnType("int");
            builder.Property(i => i.Name).HasColumnName("name").HasColumnType("VARCHAR").HasMaxLength(50);

            builder.HasOne(i => i.User).WithOne(u => u.Instructor).HasForeignKey<Instructor>(i => i.UserId).IsRequired();
            builder.HasIndex(x => x.UserId).IsUnique();

            builder.HasMany(i => i.Courses).WithOne(c => c.Instructor).HasForeignKey(c => c.InstructorId);

            builder.HasData(
                new Instructor
                {
                    InstructorId = 1,
                    Name = "John Doe",
                    Salary = 12000,
                    DepartmentId = 1,
                    UserId = 2
                }
                );

        }
    }
}
