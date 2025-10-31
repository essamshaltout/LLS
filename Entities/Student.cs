using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLS.Entities
{
    public class Student
    {
        public int StudentId { set; get; }
        public string Name { set; get; } = null!;
        public int UserId { set; get; }
        public double GPA { set; get; }
        public User User { set; get; }

        public ICollection<Enrollment> Enrollments { set; get; } = new List <Enrollment>();

        public override string ToString()
        {
            return $"Student ID : {StudentId}\tName : {Name}\tGPA : {GPA}";
        }

    }
}
