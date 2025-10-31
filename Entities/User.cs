using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LLS.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        public Student? Student { get; set; }
        public Instructor? Instructor { get; set; } 

        public override string ToString()
        {
            return $"User ID : {UserId}\tFirst Name : {FirstName}\tLast Name : {LastName}\tEmail : {Email}";
        }
    }
}
