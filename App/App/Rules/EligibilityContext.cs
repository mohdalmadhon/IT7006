using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Rules
{
    /// <summary>
    /// Everything the eligibility rules need to know about a student: completed, in-progress, failed and planned courses.
    /// </summary>
    public class EligibilityContext
    {
        private readonly HashSet<Guid> completed;
        private readonly HashSet<Guid> inProgress;
        private readonly HashSet<Guid> failed;
        private readonly HashSet<Guid> planned;

        /// <summary>
        /// Creates a context from the student's enrollments, with no planned courses.
        /// </summary>
        public EligibilityContext(IEnumerable<Enrollment> enrollments)
            : this(enrollments, null)
        {
        }

        /// <summary>
        /// Creates a context from the student's enrollments and the courses in the plan being checked.
        /// </summary>
        public EligibilityContext(IEnumerable<Enrollment> enrollments, IEnumerable<Guid> plannedCourseIds)
        {
            List<Enrollment> list = (enrollments ?? Enumerable.Empty<Enrollment>())
                .Where(e => e != null && e.Course != null)
                .ToList();
            // e.Status == EnrollmentStatus.Completed).Select(e => e.Course.Id)); => Sort the student's courses into sets once, so each rule check is a quick lookup.
            completed = new HashSet<Guid>(list.Where(e => e.Status == EnrollmentStatus.Completed).Select(e => e.Course.Id));
            inProgress = new HashSet<Guid>(list.Where(e => e.Status == EnrollmentStatus.InProgress).Select(e => e.Course.Id));
            failed = new HashSet<Guid>(list.Where(e => e.Status == EnrollmentStatus.Failed).Select(e => e.Course.Id));
            planned = new HashSet<Guid>(plannedCourseIds ?? Enumerable.Empty<Guid>());
        }

        /// <summary>
        /// Copies another context and replaces its planned courses.
        /// </summary>
        private EligibilityContext(EligibilityContext source, IEnumerable<Guid> plannedCourseIds)
        {
            completed = source.completed;
            inProgress = source.inProgress;
            failed = source.failed;
            planned = new HashSet<Guid>(plannedCourseIds ?? Enumerable.Empty<Guid>());
        }

        /// <summary>
        /// Returns true if the student has completed (passed) the course.
        /// </summary>
        public bool HasCompleted(Guid courseId)
        {
            return completed.Contains(courseId);
        }

        /// <summary>
        /// Returns true if the student is taking the course this semester or has it in the plan.
        /// </summary>
        public bool IsTaking(Guid courseId)
        {
            return inProgress.Contains(courseId);
        }

        /// <summary>
        /// Returns true if the student failed the course and has not passed it since.
        /// </summary>
        public bool HasFailed(Guid courseId)
        {
            return failed.Contains(courseId) && !completed.Contains(courseId);
        }

        /// <summary>
        /// Returns true if the course is part of the plan being checked.
        /// </summary>
        public bool IsPlanned(Guid courseId)
        {
            return planned.Contains(courseId);
        }

        /// <summary>
        /// Returns a copy of this context with a different set of planned courses.
        /// </summary>
        public EligibilityContext WithPlan(IEnumerable<Guid> plannedCourseIds)
        {
            return new EligibilityContext(this, plannedCourseIds);
        }
    }
}
