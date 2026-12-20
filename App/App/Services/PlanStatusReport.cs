using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;
using App.Rules;

namespace App.Services
{
    /// <summary>
    /// One advisee's row in the plan status report.
    /// </summary>
    public class PlanStatusRow
    {
        public Student Student { get; set; }
        public string Track { get; set; }
        public CoursePlan Plan { get; set; }
        public int BlockedCourses { get; set; }

        public string StatusText
        {
            get
            {
                if (Plan == null)
                {
                    return "NOT SUBMITTED";
                }
                if (Plan.Status == PlanStatus.Approved)
                {
                    return "APPROVED";
                }
                return Plan.Status == PlanStatus.Declined ? "DECLINED" : "SUBMITTED";
            }
        }
    }

    /// <summary>
    /// Plan status report: which advisees submitted a plan for a semester and what was decided.
    /// </summary>
    public class PlanStatusReport
    {
        public List<PlanStatusRow> Rows { get; private set; }

        public int AdviseeCount
        {
            get { return Rows.Count; }
        }

        public int SubmittedCount
        {
            get { return Rows.Count(r => r.Plan != null); }
        }

        public int PendingCount
        {
            get { return Rows.Count(r => r.Plan != null && r.Plan.Status == null); }
        }

        public int ApprovedCount
        {
            get { return Rows.Count(r => r.Plan != null && r.Plan.Status == PlanStatus.Approved); }
        }

        public int DeclinedCount
        {
            get { return Rows.Count(r => r.Plan != null && r.Plan.Status == PlanStatus.Declined); }
        }

        public int MissingCount
        {
            get { return Rows.Count(r => r.Plan == null); }
        }

        /// <summary>
        /// Builds the report from the advisees and their plans for the semester.
        /// </summary>
        public static PlanStatusReport Build(Semester semester, IEnumerable<Student> advisees, IEnumerable<CoursePlan> plans,
            IEnumerable<Enrollment> enrollments, IEnumerable<Course> allCourses, IDictionary<Guid, string> tracks)
        {
            Dictionary<Guid, Course> courses = (allCourses ?? Enumerable.Empty<Course>()).ToDictionary(c => c.Id);
            ILookup<string, Enrollment> history = (enrollments ?? Enumerable.Empty<Enrollment>()).ToLookup(e => e.StudentId);
            List<CoursePlan> semesterPlans = (plans ?? Enumerable.Empty<CoursePlan>())
                .Where(p => semester != null && p.Semester != null && p.Semester.Id == semester.Id)
                .ToList();
            EligibilityValidator validator = new EligibilityValidator();

            List<PlanStatusRow> rows = new List<PlanStatusRow>();
            foreach (Student student in (advisees ?? Enumerable.Empty<Student>()).OrderBy(s => s.GetFullName()))
            {
                // Use the student's latest plan for the semester; no plan means "not submitted".
                CoursePlan plan = semesterPlans
                    .Where(p => p.Student != null && p.Student.StudentId == student.StudentId)
                    .OrderByDescending(p => p.SubmittedAt)
                    .FirstOrDefault();

                int blocked = 0;
                // For plans still waiting for review, count the courses that break a requisite rule.
                if (plan != null && plan.Status == null)
                {
                    List<Course> full = plan.Courses.Select(c =>
                    {
                        Course match;
                        return courses.TryGetValue(c.Id, out match) ? match : c;
                    }).ToList();
                    blocked = validator.CheckPlan(full, new EligibilityContext(history[student.StudentId]))
                        .Count(r => !r.IsEligible);
                }

                string track = null;
                if (tracks != null)
                {
                    tracks.TryGetValue(student.SpecializationId, out track);
                }
                rows.Add(new PlanStatusRow
                {
                    Student = student,
                    Track = track ?? "-",
                    Plan = plan,
                    BlockedCourses = blocked
                });
            }
            return new PlanStatusReport { Rows = rows };
        }
    }
}
