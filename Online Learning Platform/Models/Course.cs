using Online_Learning_Platform.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Learning_Platform.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public CourseLevel Level { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedAt { get; set; }
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; } = default!;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;
        public ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();

    }
}
