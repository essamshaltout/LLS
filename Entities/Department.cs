using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLS.Entities
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; } = null!;

        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public override string ToString()
        {
            return $"Department ID : {DepartmentId}\tDepartment Name : {Name}";
        }
    }
}
