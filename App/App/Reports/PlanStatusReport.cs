using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Reports
{
    public class PlanStatusRow
    {
        public Student Student { get; set; }

        public string TrackName { get; set; }

        // the student's latest plan for the semester, or null if they didn't submit one
        public CoursePlan Plan { get; set; }

        public string StatusText { get; set; }

        public string CourseCodes { get; set; }
    }

    /// <summary>
    /// Advisee plan status report (screen 15): for one semester, whether each advisee's plan is
    /// waiting for review, approved, declined, or missing.
    /// </summary>
    public class PlanStatusReport
    {
        public const string Waiting = "WAITING FOR REVIEW";
        public const string Approved = "APPROVED";
        public const string Declined = "DECLINED";
        public const string NotSubmitted = "NOT SUBMITTED";

        public AdviserSemester Semester { get; private set; }

        public List<PlanStatusRow> Rows { get; private set; }

        public static PlanStatusReport Build(AdviserSemester semester, List<Student> advisees,
            Dictionary<Guid, string> trackNames, List<CoursePlan> plans, List<AdviserCourse> courses)
        {
            Dictionary<Guid, string> codes = courses.ToDictionary(c => c.Id, c => c.Code);
            List<PlanStatusRow> rows = new List<PlanStatusRow>();
            foreach (Student student in advisees)
            {
                string studentId = (student.StudentId ?? string.Empty).Trim();
                string track;
                if (!trackNames.TryGetValue(student.SpecializationId, out track))
                {
                    track = "-";
                }
                CoursePlan plan = plans
                    .Where(p => p.SemesterId == semester.Id
                        && string.Equals(p.StudentId.Trim(), studentId, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(p => p.SubmittedAt)
                    .FirstOrDefault();

                rows.Add(new PlanStatusRow
                {
                    Student = student,
                    TrackName = track,
                    Plan = plan,
                    StatusText = StatusOf(plan),
                    CourseCodes = plan == null
                        ? "-"
                        : string.Join(", ", plan.CourseIds
                            .Select(id => codes.ContainsKey(id) ? codes[id] : "?")
                            .OrderBy(code => code, StringComparer.OrdinalIgnoreCase))
                });
            }
            return new PlanStatusReport { Semester = semester, Rows = rows };
        }

        /// <summary>
        /// The status text for a plan, used by this report and the Review Plans screen.
        /// </summary>
        public static string StatusOf(CoursePlan plan)
        {
            if (plan == null)
            {
                return NotSubmitted;
            }
            if (plan.Status == null)
            {
                return Waiting;
            }
            return plan.Status == PlanStatus.Approved ? Approved : Declined;
        }

        public List<string> SummaryLines()
        {
            int submitted = Rows.Count(r => r.Plan != null);
            return new List<string>
            {
                "Semester: " + Semester.Name + " (" + Semester.StartDate.ToString("d MMM yyyy") + " to "
                    + Semester.EndDate.ToString("d MMM yyyy") + ")",
                "Advisees: " + Rows.Count + ".  Submitted: " + submitted
                    + " (" + CountOf(Waiting) + " waiting for review, " + CountOf(Approved) + " approved, "
                    + CountOf(Declined) + " declined).  Missing: " + (Rows.Count - submitted) + "."
            };
        }

        private int CountOf(string status)
        {
            return Rows.Count(r => r.StatusText == status);
        }
    }
}
