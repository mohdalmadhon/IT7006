using System;

namespace App.Models
{
    /// <summary>
    /// A student's attempt at a course in a semester, with grade and status.
    /// </summary>
    public class Enrollment
    {
        public Guid Id { get; set; }
        public string StudentId { get; set; }
        public Course Course { get; set; }
        public Semester Semester { get; set; }
        public string Grade { get; set; }
        public EnrollmentStatus Status { get; set; }

        /// <summary>
        /// Returns true if the enrollment ended in a pass.
        /// </summary>
        public bool IsPassed()
        {
            return Status == EnrollmentStatus.Completed;
        }
    }
}
