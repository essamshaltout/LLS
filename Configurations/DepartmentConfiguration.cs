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
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");
            builder.HasKey(d => d.DepartmentId);
            builder.Property(d => d.DepartmentId).HasColumnName("department_id").HasColumnType("int").ValueGeneratedOnAdd();
            builder.Property(d => d.Name).HasColumnType("VARCHAR").HasMaxLength(50);

            builder.HasMany(d => d.Instructors).WithOne(i => i.Department).HasForeignKey(i => i.DepartmentId);

            builder.HasData(
                new Department { DepartmentId = 1, Name = "Computer Science" },
                new Department { DepartmentId = 2, Name = "Mathematics" }
            );


        }
    }
}
