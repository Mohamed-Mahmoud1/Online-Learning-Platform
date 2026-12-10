using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Learning_Platform.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();
    }
}
