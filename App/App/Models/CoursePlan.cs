using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace App.Models
{
    /// <summary>
    /// A student's course plan for one semester (course_plan) and the adviser's decision on it.
    /// Like Student, it refers to other records by ID.
    /// </summary>
    public class CoursePlan
    {
        private readonly List<Guid> courseIds = new List<Guid>();

        public Guid Id { get; set; }

        public string StudentId { get; set; }

        public Guid SemesterId { get; set; }

        // null until the adviser approves or declines the plan
        public PlanStatus? Status { get; set; }

        public string AdviserRemarks { get; set; }

        public DateTime SubmittedAt { get; set; }

        /// <summary>
        /// The courses in the plan (course_plan_items). Read-only: use AddCourse and RemoveCourse to change it.
        /// </summary>
        public ReadOnlyCollection<Guid> CourseIds
        {
            get { return courseIds.AsReadOnly(); }
        }

        /// <summary>
        /// Adds a course unless it is already in the plan (course_plan_items doesn't allow duplicates).
        /// </summary>
        public void AddCourse(Guid courseId)
        {
            if (courseId == Guid.Empty)
            {
                throw new ArgumentException("Course ID cannot be empty.", nameof(courseId));
            }
            if (!courseIds.Contains(courseId))
            {
                courseIds.Add(courseId);
            }
        }

        public void RemoveCourse(Guid courseId)
        {
            courseIds.Remove(courseId);
        }

        public void Approve()
        {
            Status = PlanStatus.Approved;
        }

        public void Decline()
        {
            Status = PlanStatus.Declined;
        }
    }
}
