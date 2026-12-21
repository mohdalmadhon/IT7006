using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Services
{
    /// <summary>
    /// What a student's academic record says about one course.
    /// </summary>
    public enum AdviseeCourseState
    {
        /// <summary>No enrollment for the course.</summary>
        NotTaken,

        /// <summary>At least one enrollment with status 'completed'.</summary>
        Completed,

        /// <summary>Not completed, but enrolled now ('in-progress' or 'pending').</summary>
        Taking,

        /// <summary>Only 'failed' enrollments: the course must be retaken.</summary>
        Failed
    }

    /// <summary>
    /// The result of checking one prerequisite or corequisite of a course.
    /// </summary>
    public class AdviserRequisiteCheck
    {
        /// <summary>The required course, or null if it is not in the course catalog.</summary>
        public AdviserCourse RequiredCourse { get; set; }

        public Guid RequiredCourseId { get; set; }

        public RequisiteType Type { get; set; }

        /// <summary>The student's record for the required course.</summary>
        public AdviseeCourseState State { get; set; }

        /// <summary>For a corequisite: true if the required course is in the same plan or selection.</summary>
        public bool InSameSelection { get; set; }

        public bool IsMet { get; set; }
    }

    /// <summary>
    /// The requisite checks for one course and whether the student can take it.
    /// </summary>
    public class AdviserCourseCheck
    {
        public AdviserCourseCheck(AdviserCourse course, List<AdviserRequisiteCheck> checks)
        {
            Course = course;
            Checks = checks ?? new List<AdviserRequisiteCheck>();
        }

        public AdviserCourse Course { get; private set; }

        public List<AdviserRequisiteCheck> Checks { get; private set; }

        public bool IsEligible
        {
            get { return Checks.All(c => c.IsMet); }
        }

        public IEnumerable<AdviserRequisiteCheck> Unmet
        {
            get { return Checks.Where(c => !c.IsMet); }
        }
    }

    /// <summary>
    /// Minimal prerequisite and corequisite check for the adviser screens, using only the
    /// rule stated in the project brief and the course_prerequisite table:
    ///   - a prerequisite ('PRE') is met when the student has completed (passed) that course;
    ///   - a corequisite ('CO') is met when the student has completed it, is taking it now,
    ///     or it is in the same plan or selection.
    ///
    /// The Student Side owns the full eligibility rules (EligibilityValidator with the
    /// prerequisite and corequisite rule strategies). When that exists on main, the adviser
    /// screens should call it and this class should be removed.
    /// </summary>
    public class AdviserEligibility
    {
        private readonly Dictionary<Guid, AdviserCourse> catalog;
        private readonly Dictionary<Guid, AdviseeCourseState> states = new Dictionary<Guid, AdviseeCourseState>();

        /// <summary>
        /// Prepares the check for one student.
        /// </summary>
        /// <param name="courses">The course catalog with requisites.</param>
        /// <param name="studentRecord">The student's enrollments only.</param>
        public AdviserEligibility(IEnumerable<AdviserCourse> courses, IEnumerable<AdviseeRecordEntry> studentRecord)
        {
            catalog = new Dictionary<Guid, AdviserCourse>();
            foreach (AdviserCourse course in courses ?? Enumerable.Empty<AdviserCourse>())
            {
                if (course != null)
                {
                    catalog[course.Id] = course;
                }
            }

            foreach (IGrouping<Guid, AdviseeRecordEntry> group in (studentRecord ?? Enumerable.Empty<AdviseeRecordEntry>())
                .Where(r => r != null)
                .GroupBy(r => r.CourseId))
            {
                AdviseeCourseState state;
                if (group.Any(r => r.Status == EnrollmentStatus.Completed))
                {
                    state = AdviseeCourseState.Completed;
                }
                else if (group.Any(r => r.Status == EnrollmentStatus.InProgress || r.Status == EnrollmentStatus.Pending))
                {
                    state = AdviseeCourseState.Taking;
                }
                else if (group.Any(r => r.Status == EnrollmentStatus.Failed))
                {
                    state = AdviseeCourseState.Failed;
                }
                else
                {
                    state = AdviseeCourseState.NotTaken;
                }
                states[group.Key] = state;
            }
        }

        /// <summary>
        /// Returns what the student's record says about the course.
        /// </summary>
        public AdviseeCourseState StateOf(Guid courseId)
        {
            AdviseeCourseState state;
            return states.TryGetValue(courseId, out state) ? state : AdviseeCourseState.NotTaken;
        }

        /// <summary>
        /// Checks every prerequisite and corequisite of the course.
        /// </summary>
        /// <param name="course">The course to check.</param>
        /// <param name="sameSelection">IDs of the other courses in the same plan or selection (may be null).</param>
        public AdviserCourseCheck Check(AdviserCourse course, ICollection<Guid> sameSelection)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }

            List<AdviserRequisiteCheck> checks = new List<AdviserRequisiteCheck>();
            foreach (AdviserRequisite requisite in course.Requisites)
            {
                AdviserCourse required;
                catalog.TryGetValue(requisite.RequiredCourseId, out required);
                AdviseeCourseState state = StateOf(requisite.RequiredCourseId);
                bool inSelection = sameSelection != null && sameSelection.Contains(requisite.RequiredCourseId);

                bool met = requisite.Type == RequisiteType.Prerequisite
                    ? state == AdviseeCourseState.Completed
                    : state == AdviseeCourseState.Completed || state == AdviseeCourseState.Taking || inSelection;

                checks.Add(new AdviserRequisiteCheck
                {
                    RequiredCourse = required,
                    RequiredCourseId = requisite.RequiredCourseId,
                    Type = requisite.Type,
                    State = state,
                    InSameSelection = inSelection,
                    IsMet = met
                });
            }
            return new AdviserCourseCheck(course, checks);
        }

        /// <summary>
        /// Returns the offered courses the student could still choose: part of the student's
        /// curriculum (common courses and the student's own track), and neither completed nor
        /// being taken now. Failed courses are included so they can be retaken. Ordered by code.
        /// </summary>
        public List<AdviserCourse> Choices(IEnumerable<Guid> offeredCourseIds, Guid specializationId)
        {
            return (offeredCourseIds ?? Enumerable.Empty<Guid>())
                .Distinct()
                .Select(id =>
                {
                    AdviserCourse course;
                    return catalog.TryGetValue(id, out course) ? course : null;
                })
                .Where(c => c != null && c.IsInCurriculumOf(specializationId))
                .Where(c => StateOf(c.Id) != AdviseeCourseState.Completed && StateOf(c.Id) != AdviseeCourseState.Taking)
                .OrderBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// Describes the requisite checks for display, for example
        /// "Pre IT6002 ✓ completed; Co IT7002 ✕ not taken". Returns "None" for a course without requisites.
        /// </summary>
        public static string Describe(AdviserCourseCheck check)
        {
            if (check == null || check.Checks.Count == 0)
            {
                return "None";
            }
            return string.Join("; ", check.Checks.Select(c =>
                (c.Type == RequisiteType.Prerequisite ? "Pre " : "Co ")
                + (c.RequiredCourse == null ? "(unknown course)" : c.RequiredCourse.Code)
                + (c.IsMet ? " ✓ " : " ✕ ")
                + (c.InSameSelection && c.State != AdviseeCourseState.Completed && c.State != AdviseeCourseState.Taking
                    ? "in the same plan"
                    : StateText(c.State))));
        }

        /// <summary>
        /// Lower-case text for a course state, used in requisite descriptions.
        /// </summary>
        public static string StateText(AdviseeCourseState state)
        {
            switch (state)
            {
                case AdviseeCourseState.Completed:
                    return "completed";
                case AdviseeCourseState.Taking:
                    return "taking now";
                case AdviseeCourseState.Failed:
                    return "failed";
                default:
                    return "not taken";
            }
        }
    }
}
