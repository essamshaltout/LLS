using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LLS.Enums;

namespace LLS.Entities
{
    public class Enrollment
    {
        public int StudentId { set; get; }
        public int CourseId { set; get; }
        public GradeLetter Grade {  set; get; }

        public Student Student { set; get; }
        public Course Course { set; get; }

        public override string ToString()
        {
            return $"Student ID : {StudentId}\tCourse ID : {CourseId}\tGrade : {Grade}";
        }
    }
}
