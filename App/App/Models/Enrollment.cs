using System;

namespace App.Models
{
    // A student's attempt at a course in a semester, with grade and status
    public class Enrollment
    {
        public Guid Id { get; set; }
        public string StudentId { get; set; }
        public Course Course { get; set; }
        public Semester Semester { get; set; }
        public string Grade { get; set; }
        public EnrollmentStatus Status { get; set; }

        public bool IsPassed()
        {
            return Status == EnrollmentStatus.Completed;
        }
    }
}
