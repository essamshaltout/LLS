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
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("Courses");
            builder.HasKey(c => c.CourseId);
            builder.Property(c => c.CourseId).HasColumnName("course_id").HasColumnType("int").ValueGeneratedOnAdd();
            builder.Property(c => c.Title).HasColumnType("VARCHAR").HasMaxLength(100);
            builder.Property(c => c.InstructorId).HasColumnType("int").HasColumnName("instructor_id");
            builder.HasMany(c => c.Enrollments).WithOne(e => e.Course).HasForeignKey(e => e.CourseId);

            builder.HasData(
                new Course
                {
                    CourseId = 1,
                    Title = "Database Systems",
                    InstructorId = 1
                },
                new Course
                {
                    CourseId = 2,
                    Title = "Operating Systems",
                    InstructorId = 1
                }
            );


        }
    }
}
