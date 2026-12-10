using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Learning_Platform.Models
{
    internal class Instructor
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? Bio { get; set; }
        public DateTime JoinedAt { get; set; }
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
