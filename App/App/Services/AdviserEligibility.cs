using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Services
{
    /// <summary>
    /// Where a course stands in a student's record. Pending means registered but not taken yet,
    /// as the project brief describes it.
    /// </summary>
    public enum AdviseeCourseState
    {
        NotTaken,
        Pending,
        Taking,
        Completed,
        Failed
    }

    /// <summary>
    /// The result for one prerequisite or corequisite of a course.
    /// </summary>
    public class AdviserRequisiteCheck
    {
        // null if the required course is missing from the catalog
        public AdviserCourse RequiredCourse { get; set; }

        public RequisiteType Type { get; set; }

        public AdviseeCourseState State { get; set; }

        // for a corequisite: the required course is in the same plan or semester
        public bool InSameSelection { get; set; }

        public bool IsMet { get; set; }
    }

    /// <summary>
    /// The requisite results for one course.
    /// </summary>
    public class AdviserCourseCheck
    {
        public AdviserCourseCheck(AdviserCourse course, List<AdviserRequisiteCheck> checks)
        {
            Course = course;
            Checks = checks;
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
    /// Checks one student's prerequisites and corequisites using the rule in the brief:
    /// a prerequisite must be completed; a corequisite must be completed, in progress, or
    /// taken at the same time. This is a stand-in until the Student Side eligibility rules
    /// are on main, and should then be replaced by them.
    /// </summary>
    public class AdviserEligibility
    {
        private readonly Dictionary<Guid, AdviserCourse> catalog;
        private readonly Dictionary<Guid, AdviseeCourseState> states = new Dictionary<Guid, AdviseeCourseState>();

        public AdviserEligibility(IEnumerable<AdviserCourse> courses, IEnumerable<AdviseeRecordEntry> studentRecord)
        {
            catalog = courses.ToDictionary(c => c.Id);

            // a course can have several enrollments (for example failed, then retaken),
            // so the best result counts: completed, then in progress, then pending, then failed
            foreach (IGrouping<Guid, AdviseeRecordEntry> enrollments in studentRecord.GroupBy(r => r.CourseId))
            {
                if (enrollments.Any(r => r.Status == EnrollmentStatus.Completed))
                {
                    states[enrollments.Key] = AdviseeCourseState.Completed;
                }
                else if (enrollments.Any(r => r.Status == EnrollmentStatus.InProgress))
                {
                    states[enrollments.Key] = AdviseeCourseState.Taking;
                }
                else if (enrollments.Any(r => r.Status == EnrollmentStatus.Pending))
                {
                    states[enrollments.Key] = AdviseeCourseState.Pending;
                }
                else
                {
                    states[enrollments.Key] = AdviseeCourseState.Failed;
                }
            }
        }

        public AdviseeCourseState StateOf(Guid courseId)
        {
            AdviseeCourseState state;
            return states.TryGetValue(courseId, out state) ? state : AdviseeCourseState.NotTaken;
        }

        /// <summary>
        /// Checks every requisite of a course. sameSelection holds the other courses being
        /// taken at the same time, which can satisfy a corequisite.
        /// </summary>
        public AdviserCourseCheck Check(AdviserCourse course, ICollection<Guid> sameSelection)
        {
            List<AdviserRequisiteCheck> checks = new List<AdviserRequisiteCheck>();
            foreach (AdviserRequisite requisite in course.Requisites)
            {
                AdviserCourse required;
                catalog.TryGetValue(requisite.RequiredCourseId, out required);
                AdviseeCourseState state = StateOf(requisite.RequiredCourseId);
                bool inSelection = requisite.Type == RequisiteType.Corequisite && sameSelection.Contains(requisite.RequiredCourseId);

                bool met = state == AdviseeCourseState.Completed
                    || (requisite.Type == RequisiteType.Corequisite && (state == AdviseeCourseState.Taking || inSelection));

                checks.Add(new AdviserRequisiteCheck
                {
                    RequiredCourse = required,
                    Type = requisite.Type,
                    State = state,
                    InSameSelection = inSelection,
                    IsMet = met
                });
            }
            return new AdviserCourseCheck(course, checks);
        }

        /// <summary>
        /// Checks courses that would be taken together. A corequisite only counts if that course
        /// can be taken too, so courses that fail are taken out and the rest checked again until
        /// nothing changes.
        /// </summary>
        public List<AdviserCourseCheck> CheckTogether(List<AdviserCourse> courses)
        {
            HashSet<Guid> selection = new HashSet<Guid>(courses.Select(c => c.Id));
            HashSet<Guid> together = new HashSet<Guid>(selection);
            while (true)
            {
                List<AdviserCourseCheck> checks = courses.Select(c => Check(c, together)).ToList();
                HashSet<Guid> eligible = new HashSet<Guid>(checks.Where(c => c.IsEligible).Select(c => c.Course.Id));
                if (eligible.SetEquals(together))
                {
                    // a corequisite that was taken out is still in the selection, so say so instead of "not taken"
                    foreach (AdviserRequisiteCheck requisite in checks.SelectMany(c => c.Unmet))
                    {
                        if (requisite.Type == RequisiteType.Corequisite && requisite.RequiredCourse != null
                            && selection.Contains(requisite.RequiredCourse.Id))
                        {
                            requisite.InSameSelection = true;
                        }
                    }
                    return checks;
                }
                together = eligible;
            }
        }

        /// <summary>
        /// The offered courses the student could still take: in their curriculum, and not completed,
        /// in progress or already registered (pending). Failed courses stay in so they can be retaken.
        /// </summary>
        public List<AdviserCourse> Choices(IEnumerable<Guid> offeredCourseIds, Guid specializationId)
        {
            return offeredCourseIds
                .Where(id => catalog.ContainsKey(id))
                .Select(id => catalog[id])
                .Where(c => c.IsInCurriculumOf(specializationId))
                .Where(c => StateOf(c.Id) == AdviseeCourseState.NotTaken || StateOf(c.Id) == AdviseeCourseState.Failed)
                .OrderBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// Text for the requisites column, for example "Pre IT6002 completed; Co IT7002 not taken - not met".
        /// A blocked corequisite in the same plan reads "Co IT7002 in the same plan, but its own requisites aren't met".
        /// </summary>
        public static string Describe(AdviserCourseCheck check)
        {
            if (check.Checks.Count == 0)
            {
                return "None";
            }
            return string.Join("; ", check.Checks.Select(c =>
            {
                string course = (c.Type == RequisiteType.Prerequisite ? "Pre " : "Co ")
                    + (c.RequiredCourse == null ? "(unknown course)" : c.RequiredCourse.Code);
                bool onRecord = c.State == AdviseeCourseState.Completed || c.State == AdviseeCourseState.Taking;
                if (c.InSameSelection && !onRecord)
                {
                    return course + (c.IsMet ? " in the same plan" : " in the same plan, but its own requisites aren't met");
                }
                return course + " " + StateText(c.State) + (c.IsMet ? string.Empty : " - not met");
            }));
        }

        public static string StateText(AdviseeCourseState state)
        {
            switch (state)
            {
                case AdviseeCourseState.Completed:
                    return "completed";
                case AdviseeCourseState.Taking:
                    return "in progress";
                case AdviseeCourseState.Pending:
                    return "pending";
                case AdviseeCourseState.Failed:
                    return "failed";
                default:
                    return "not taken";
            }
        }
    }
}
