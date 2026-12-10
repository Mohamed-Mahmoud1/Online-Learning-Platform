using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Online_Learning_Platform.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Online_Learning_Platform.Configurations
{
    internal class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => new 
            {
                e.StudentId,
                e.CourseId 
            });

            builder.Property(e => e.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(e => e.Grade)
                   .HasPrecision(5, 2);

            builder.ToTable(t => t.HasCheckConstraint("CK_Enrollments_Progress", "Progress BETWEEN 0 AND 100"));


            builder.HasOne(e => e.Student)
                   .WithMany(s => s.Enrollments)
                   .HasForeignKey(e => e.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Course)
                   .WithMany(c => c.Enrollments)
                   .HasForeignKey(e => e.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
