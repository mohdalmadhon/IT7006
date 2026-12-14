using System;

namespace App.Models
{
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
