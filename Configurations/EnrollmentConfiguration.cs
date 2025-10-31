using LLS.Entities;
using LLS.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLS.Configurations
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            //     public int StudentId { set; get; }
            //public int CourseId { set; get; }
            //public GradeLetter Grade { set; get; }
            builder.ToTable("Enrollments");
            builder.HasKey(e => new { e.StudentId, e.CourseId});
            builder.Property(e => e.StudentId).HasColumnName("student_id").HasColumnType("int");
            builder.Property(e => e.CourseId).HasColumnName("course_id").HasColumnType("int");
            builder.Property(e => e.Grade).HasConversion(x => x.ToString(), x => (GradeLetter) Enum.Parse(typeof(GradeLetter),x));

            builder.HasData(
                new Enrollment
                {
                    StudentId = 1,
                    CourseId = 1,
                    Grade = GradeLetter.A
                },
                new Enrollment
                {
                    StudentId = 1,
                    CourseId = 2,
                    Grade = GradeLetter.BPlus
                }
            );

        }
    }
}