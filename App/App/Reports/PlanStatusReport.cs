using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Reports
{
    /// <summary>
    /// One advisee in the plan status report.
    /// </summary>
    public class PlanStatusRow
    {
        public Student Student { get; set; }

        public string TrackName { get; set; }

        /// <summary>The student's latest plan for the semester, or null if none was submitted.</summary>
        public CoursePlan Plan { get; set; }

        /// <summary>NOT SUBMITTED, SUBMITTED (waiting for review), APPROVED or DECLINED.</summary>
        public string StatusText { get; set; }

        /// <summary>The course codes in the plan, or "-" when there is no plan.</summary>
        public string CourseCodes { get; set; }
    }

    /// <summary>
    /// Task 15: the plan status of every advisee for one semester: submitted (waiting for
    /// review), approved, declined, or missing (no plan submitted).
    /// </summary>
    public class PlanStatusReport
    {
        public const string NotSubmitted = "NOT SUBMITTED";
        public const string Submitted = "SUBMITTED";
        public const string Approved = "APPROVED";
        public const string Declined = "DECLINED";

        public AdviserSemester Semester { get; private set; }

        public List<PlanStatusRow> Rows { get; private set; }

        public int AdviseeCount
        {
            get { return Rows.Count; }
        }

        /// <summary>Advisees who submitted a plan for the semester, whatever its status.</summary>
        public int SubmittedCount
        {
            get { return Rows.Count(r => r.Plan != null); }
        }

        /// <summary>Submitted plans still waiting for the adviser's decision.</summary>
        public int WaitingCount
        {
            get { return Rows.Count(r => r.StatusText == Submitted); }
        }

        public int ApprovedCount
        {
            get { return Rows.Count(r => r.StatusText == Approved); }
        }

        public int DeclinedCount
        {
            get { return Rows.Count(r => r.StatusText == Declined); }
        }

        /// <summary>Advisees with no plan for the semester.</summary>
        public int MissingCount
        {
            get { return Rows.Count(r => r.Plan == null); }
        }

        /// <summary>
        /// Builds the report for one semester.
        /// </summary>
        /// <param name="semester">The semester the plans are for.</param>
        /// <param name="advisees">The adviser's students.</param>
        /// <param name="trackNames">Specialization names by ID.</param>
        /// <param name="plans">The advisees' plans (any semester).</param>
        /// <param name="courses">The course catalog, used to show course codes.</param>
        public static PlanStatusReport Build(AdviserSemester semester, IEnumerable<Student> advisees,
            IDictionary<Guid, string> trackNames, IEnumerable<CoursePlan> plans, IEnumerable<AdviserCourse> courses)
        {
            if (semester == null)
            {
                throw new ArgumentNullException(nameof(semester));
            }

            Dictionary<Guid, AdviserCourse> courseById = (courses ?? Enumerable.Empty<AdviserCourse>())
                .Where(c => c != null)
                .ToDictionary(c => c.Id);
            List<CoursePlan> semesterPlans = (plans ?? Enumerable.Empty<CoursePlan>())
                .Where(p => p != null && p.SemesterId == semester.Id && p.StudentId != null)
                .ToList();

            PlanStatusReport report = new PlanStatusReport
            {
                Semester = semester,
                Rows = new List<PlanStatusRow>()
            };
            foreach (Student student in (advisees ?? Enumerable.Empty<Student>()).Where(s => s != null))
            {
                string track;
                if (trackNames == null || !trackNames.TryGetValue(student.SpecializationId, out track))
                {
                    track = "-";
                }

                // The latest plan the student submitted for this semester.
                CoursePlan plan = semesterPlans
                    .Where(p => string.Equals(p.StudentId.Trim(), (student.StudentId ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(p => p.SubmittedAt)
                    .FirstOrDefault();

                report.Rows.Add(new PlanStatusRow
                {
                    Student = student,
                    TrackName = track,
                    Plan = plan,
                    StatusText = StatusOf(plan),
                    CourseCodes = plan == null
                        ? "-"
                        : string.Join(", ", plan.CourseIds
                            .Select(id =>
                            {
                                AdviserCourse course;
                                return courseById.TryGetValue(id, out course) ? course.Code : "?";
                            })
                            .OrderBy(code => code, StringComparer.OrdinalIgnoreCase))
                });
            }
            report.Rows = report.Rows
                .OrderBy(r => r.Student.GetFullName(), StringComparer.OrdinalIgnoreCase)
                .ToList();
            return report;
        }

        /// <summary>
        /// Returns the report status text for a plan (NOT SUBMITTED when the plan is null).
        /// </summary>
        public static string StatusOf(CoursePlan plan)
        {
            if (plan == null)
            {
                return NotSubmitted;
            }
            if (plan.Status == PlanStatus.Approved)
            {
                return Approved;
            }
            if (plan.Status == PlanStatus.Declined)
            {
                return Declined;
            }
            return Submitted;
        }

        /// <summary>
        /// Short summary lines shown above the report table.
        /// </summary>
        public List<string> SummaryLines()
        {
            return new List<string>
            {
                "Semester: " + Semester.Name + " (" + Semester.StartDate.ToString("d MMM yyyy") + " to "
                    + Semester.EndDate.ToString("d MMM yyyy") + ")",
                "Advisees: " + AdviseeCount + ".  Submitted: " + SubmittedCount + " (" + WaitingCount + " waiting for review, "
                    + ApprovedCount + " approved, " + DeclinedCount + " declined).  Missing: " + MissingCount + "."
            };
        }
    }
}
