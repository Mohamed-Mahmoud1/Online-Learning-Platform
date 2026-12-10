using Online_Learning_Platform.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Learning_Platform.Models
{
    internal class Enrollment
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = default!;
        public int CourseId { get; set; }
        public Course Course { get; set; } = default!;
        public DateTime EnrolledAt { get; set; }
        public int Progress { get; set; }
        public EnrollmentStatus Status { get; set; }
        public decimal? Grade { get; set; }
    }
}
