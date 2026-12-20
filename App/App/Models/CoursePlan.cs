using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace App.Models
{
    /// <summary>
    /// A course plan that a student submits for one semester, and the adviser's
    /// decision on it. Maps to the course_plan table; the courses in the plan
    /// map to the course_plan_items table.
    ///
    /// Like the Student model, related records are held by their IDs
    /// (StudentId, SemesterId, CourseIds) rather than as objects.
    /// </summary>
    public class CoursePlan
    {
        private readonly List<Guid> courseIds;
        private readonly ReadOnlyCollection<Guid> readOnlyCourseIds;

        /// <summary>
        /// Creates an empty plan with no courses.
        /// </summary>
        public CoursePlan()
        {
            courseIds = new List<Guid>();
            readOnlyCourseIds = courseIds.AsReadOnly();
        }

        /// <summary>course_plan.ID (primary key).</summary>
        public Guid Id { get; set; }

        /// <summary>course_plan.student_id: the students.ID of the student who owns the plan.</summary>
        public string StudentId { get; set; }

        /// <summary>course_plan.semester_id: the semesters.ID the plan is for.</summary>
        public Guid SemesterId { get; set; }

        /// <summary>
        /// course_plan.status. Null when no decision has been stored (the column is NULL);
        /// otherwise Approved ('approved') or Declined ('declined').
        /// </summary>
        public PlanStatus? Status { get; set; }

        /// <summary>course_plan.adviser_remarks (up to 500 characters). Null when no remarks are stored.</summary>
        public string AdviserRemarks { get; set; }

        /// <summary>
        /// course_plan.submitted_at. Set by SQL Server (SYSDATETIME() default) when the
        /// plan is added, and read back by CoursePlanRepository.Add.
        /// </summary>
        public DateTime SubmittedAt { get; set; }

        /// <summary>
        /// The courses.ID of every course in the plan (course_plan_items.course_id), as a
        /// read-only view of the plan's course list. It always shows the current courses,
        /// but it cannot be used to change them: it is a ReadOnlyCollection wrapper, so it
        /// cannot be cast back to the internal List, and its IList methods (Add, Remove,
        /// Clear, the indexer setter) throw NotSupportedException. Use AddCourse and
        /// RemoveCourse to change the list.
        /// </summary>
        public ReadOnlyCollection<Guid> CourseIds
        {
            get { return readOnlyCourseIds; }
        }

        /// <summary>
        /// Adds a course to the plan. A course that is already in the plan is not
        /// added again, because course_plan_items does not allow duplicates.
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

        /// <summary>
        /// Removes a course from the plan. Does nothing if the course is not in the plan.
        /// </summary>
        public void RemoveCourse(Guid courseId)
        {
            courseIds.Remove(courseId);
        }

        /// <summary>
        /// Marks the plan as approved. Call CoursePlanRepository.Update to save it.
        /// </summary>
        public void Approve()
        {
            Status = PlanStatus.Approved;
        }

        /// <summary>
        /// Marks the plan as declined. Call CoursePlanRepository.Update to save it.
        /// </summary>
        public void Decline()
        {
            Status = PlanStatus.Declined;
        }
    }
}
