using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLS.Entities
{
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string Name { get; set; } = null!;
        public int Salary { set; get; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public int UserId { set; get; }
        public User User { set; get; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public override string ToString()
        {
            return $"Instructor ID : {InstructorId}\tName : {Name}\tSalary : {Salary}";
        }
    }
}
