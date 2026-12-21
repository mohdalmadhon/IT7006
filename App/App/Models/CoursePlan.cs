using System;
using System.Collections.Generic;
using System.Linq;

namespace App.Models
{
    // A student's course selection for a semester, sent to the adviser for review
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

        public void RemoveCourse(Course course)
        {
            if (course != null)
            {
                Courses.RemoveAll(c => c.Id == course.Id);
            }
        }

        public void Approve(string remarks = null)
        {
            Status = PlanStatus.Approved;
            AdviserRemarks = remarks;
        }

        public void Decline(string remarks = null)
        {
            Status = PlanStatus.Declined;
            AdviserRemarks = remarks;
        }
    }
}
