using System;
using System.Collections.Generic;
using System.Linq;

namespace App.Models
{
    /// <summary>
    /// A student's course selection for a semester, sent to the adviser for review.
    /// </summary>
    public class CoursePlan
    {
        public Guid Id { get; set; }
        public Student Student { get; set; }
        public Semester Semester { get; set; }
        public PlanStatus? Status { get; set; }
        public string AdviserRemarks { get; set; }
        public DateTime SubmittedAt { get; set; }
        public List<Course> Courses { get; } = new List<Course>();

        public bool IsWaitingForReview
        {
            get { return Status == null; }
        }

        /// <summary>
        /// Adds a course to the plan if it is not already in it.
        /// </summary>
        public void AddCourse(Course course)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            if (!Courses.Any(c => c.Id == course.Id))
            {
                Courses.Add(course);
            }
        }

        /// <summary>
        /// Removes a course from the plan.
        /// </summary>
        public void RemoveCourse(Course course)
        {
            if (course != null)
            {
                Courses.RemoveAll(c => c.Id == course.Id);
            }
        }

        /// <summary>
        /// Marks the plan as approved, with optional adviser remarks.
        /// </summary>
        public void Approve(string remarks = null)
        {
            Status = PlanStatus.Approved;
            AdviserRemarks = remarks;
        }

        /// <summary>
        /// Marks the plan as declined, with optional adviser remarks.
        /// </summary>
        public void Decline(string remarks = null)
        {
            Status = PlanStatus.Declined;
            AdviserRemarks = remarks;
        }
    }
}
