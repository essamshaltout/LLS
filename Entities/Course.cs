using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLS.Entities
{
    public class Course
    {
        public int CourseId { set; get; }
        public string Title { set; get; } = null!;
        public int InstructorId { set; get; }

        public Instructor Instructor { set; get; }
        public ICollection<Enrollment> Enrollments { set; get; } = new List<Enrollment>();

        public override string ToString()
        {
            return $"Course ID : {CourseId}\tTitle : {Title}";
        }
    }
}
