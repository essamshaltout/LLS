using LLS.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLS.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");
            builder.HasKey(s => s.StudentId);
            builder.Property(s => s.StudentId).HasColumnName("student_id").HasColumnType("int").ValueGeneratedOnAdd();
            builder.Property(s => s.Name).HasColumnName("name").HasColumnType("VARCHAR").HasMaxLength(50);
            builder.Property(s => s.UserId).HasColumnName("user_id").HasColumnType("int");
            builder.Property(s => s.GPA).HasColumnName("gpa").HasColumnType("decimal").HasPrecision(3, 2);

            builder.HasOne(s => s.User).WithOne(u => u.Student).HasForeignKey<Student>(s => s.UserId).IsRequired();
            builder.HasIndex(x => x.UserId).IsUnique();

            builder.HasMany(s => s.Enrollments).WithOne(e => e.Student).HasForeignKey(e => e.StudentId);

            builder.HasData(
                new Student
                {
                    StudentId = 1,
                    Name = "Essam Shaltout",
                    GPA = 3.8,
                    UserId = 1
                }
            );

        }
    }
}
