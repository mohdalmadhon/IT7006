using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Rules
{
    // Everything the eligibility rules need to know about a student: completed, in-progress, failed and planned courses
    public class EligibilityContext
    {
        private readonly HashSet<Guid> completed;
        private readonly HashSet<Guid> inProgress;
        private readonly HashSet<Guid> failed;
        private readonly HashSet<Guid> planned;

        public EligibilityContext(IEnumerable<Enrollment> enrollments)
            : this(enrollments, null)
        {
        }

        public EligibilityContext(IEnumerable<Enrollment> enrollments, IEnumerable<Guid> plannedCourseIds)
        {
            List<Enrollment> list = (enrollments ?? Enumerable.Empty<Enrollment>())
                .Where(e => e != null && e.Course != null)
                .ToList();
            // Sort the student's courses into sets once, so each rule check is a quick lookup
            completed = new HashSet<Guid>(list.Where(e => e.Status == EnrollmentStatus.Completed).Select(e => e.Course.Id));
            inProgress = new HashSet<Guid>(list.Where(e => e.Status == EnrollmentStatus.InProgress).Select(e => e.Course.Id));
            failed = new HashSet<Guid>(list.Where(e => e.Status == EnrollmentStatus.Failed).Select(e => e.Course.Id));
            planned = new HashSet<Guid>(plannedCourseIds ?? Enumerable.Empty<Guid>());
        }

        private EligibilityContext(EligibilityContext source, IEnumerable<Guid> plannedCourseIds)
        {
            completed = source.completed;
            inProgress = source.inProgress;
            failed = source.failed;
            planned = new HashSet<Guid>(plannedCourseIds ?? Enumerable.Empty<Guid>());
        }

        public bool HasCompleted(Guid courseId)
        {
            return completed.Contains(courseId);
        }

        public bool IsTaking(Guid courseId)
        {
            return inProgress.Contains(courseId);
        }

        public bool HasFailed(Guid courseId)
        {
            return failed.Contains(courseId) && !completed.Contains(courseId);
        }

        public bool IsPlanned(Guid courseId)
        {
            return planned.Contains(courseId);
        }

        public EligibilityContext WithPlan(IEnumerable<Guid> plannedCourseIds)
        {
            return new EligibilityContext(this, plannedCourseIds);
        }
    }
}
