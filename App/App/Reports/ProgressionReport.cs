using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using App.Models;
using App.Services;

namespace App.Reports
{
    /// <summary>
    /// One completed course in the progression report.
    /// </summary>
    public class ProgressionCompletedRow
    {
        public AdviserCourse Course { get; set; }

        /// <summary>"Common", "Track", or "Other track" for a course outside the student's curriculum.</summary>
        public string Type { get; set; }

        public string SemesterName { get; set; }

        public string Grade { get; set; }
    }

    /// <summary>
    /// One curriculum course the student has not completed yet.
    /// </summary>
    public class ProgressionRemainingRow
    {
        public AdviserCourse Course { get; set; }

        /// <summary>"Common" or "Track".</summary>
        public string Type { get; set; }

        /// <summary>"In progress", "Retake (failed)" or "Not taken".</summary>
        public string Status { get; set; }

        /// <summary>The first upcoming semester that offers the course, or "Not scheduled".</summary>
        public string NextOffered { get; set; }
    }

    /// <summary>
    /// Task 14: the course progression of one advisee against the curriculum of their
    /// specialization (common courses plus the courses of the student's own track).
    /// Only stored data is used: no GPA, graduation estimate or elective categories,
    /// because the project has no rules for those.
    /// </summary>
    public class ProgressionReport
    {
        public const string NotScheduled = "Not scheduled";

        public Student Student { get; private set; }

        public string TrackName { get; private set; }

        public int CurriculumCount { get; private set; }

        public int CompletedCount { get; private set; }

        public int InProgressCount { get; private set; }

        /// <summary>Completed curriculum courses as a whole percentage of the curriculum (0 when the curriculum is empty).</summary>
        public int Percent { get; private set; }

        public int CommonTotal { get; private set; }

        public int CommonCompleted { get; private set; }

        public int TrackTotal { get; private set; }

        public int TrackCompleted { get; private set; }

        /// <summary>Every completed course in the record, oldest semester first.</summary>
        public List<ProgressionCompletedRow> Completed { get; private set; }

        /// <summary>Curriculum courses not completed yet, ordered by code.</summary>
        public List<ProgressionRemainingRow> Remaining { get; private set; }

        /// <summary>Curriculum courses that were failed and not passed since.</summary>
        public List<AdviserCourse> ToRetake { get; private set; }

        /// <summary>
        /// Builds the report for one student.
        /// </summary>
        /// <param name="student">The advisee.</param>
        /// <param name="trackName">The student's specialization name.</param>
        /// <param name="courses">The full course catalog.</param>
        /// <param name="studentRecord">The student's enrollments only.</param>
        /// <param name="semesters">All semesters.</param>
        /// <param name="offerings">Course IDs offered in each semester, by semester ID.</param>
        /// <param name="today">Today's date; semesters starting after it count as upcoming.</param>
        public static ProgressionReport Build(Student student, string trackName, IEnumerable<AdviserCourse> courses,
            IEnumerable<AdviseeRecordEntry> studentRecord, IEnumerable<AdviserSemester> semesters,
            IDictionary<Guid, HashSet<Guid>> offerings, DateTime today)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            List<AdviserCourse> catalog = (courses ?? Enumerable.Empty<AdviserCourse>()).Where(c => c != null).ToList();
            List<AdviseeRecordEntry> record = (studentRecord ?? Enumerable.Empty<AdviseeRecordEntry>()).Where(r => r != null).ToList();
            Dictionary<Guid, AdviserCourse> courseById = catalog.ToDictionary(c => c.Id);
            Dictionary<Guid, AdviserSemester> semesterById = (semesters ?? Enumerable.Empty<AdviserSemester>())
                .Where(s => s != null)
                .ToDictionary(s => s.Id);
            List<AdviserSemester> upcoming = semesterById.Values
                .Where(s => s.StartDate.Date > today.Date)
                .OrderBy(s => s.StartDate)
                .ToList();

            AdviserEligibility eligibility = new AdviserEligibility(catalog, record);
            List<AdviserCourse> curriculum = catalog
                .Where(c => c.IsInCurriculumOf(student.SpecializationId))
                .OrderBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
                .ToList();

            ProgressionReport report = new ProgressionReport
            {
                Student = student,
                TrackName = string.IsNullOrWhiteSpace(trackName) ? "-" : trackName,
                CurriculumCount = curriculum.Count,
                CompletedCount = curriculum.Count(c => eligibility.StateOf(c.Id) == AdviseeCourseState.Completed),
                InProgressCount = curriculum.Count(c => eligibility.StateOf(c.Id) == AdviseeCourseState.Taking),
                CommonTotal = curriculum.Count(c => c.IsCommon),
                CommonCompleted = curriculum.Count(c => c.IsCommon && eligibility.StateOf(c.Id) == AdviseeCourseState.Completed),
                TrackTotal = curriculum.Count(c => !c.IsCommon),
                TrackCompleted = curriculum.Count(c => !c.IsCommon && eligibility.StateOf(c.Id) == AdviseeCourseState.Completed),
                Completed = new List<ProgressionCompletedRow>(),
                Remaining = new List<ProgressionRemainingRow>(),
                ToRetake = new List<AdviserCourse>()
            };
            report.Percent = report.CurriculumCount == 0
                ? 0
                : (int)Math.Round(report.CompletedCount * 100.0 / report.CurriculumCount, MidpointRounding.AwayFromZero);

            // Completed courses, each listed once with the semester and grade of its completed enrollment.
            foreach (AdviseeRecordEntry entry in record
                .Where(r => r.Status == EnrollmentStatus.Completed && courseById.ContainsKey(r.CourseId))
                .GroupBy(r => r.CourseId)
                .Select(g => g.OrderByDescending(r => SemesterStart(semesterById, r.SemesterId)).First())
                .OrderBy(r => SemesterStart(semesterById, r.SemesterId))
                .ThenBy(r => courseById[r.CourseId].Code, StringComparer.OrdinalIgnoreCase))
            {
                AdviserCourse course = courseById[entry.CourseId];
                report.Completed.Add(new ProgressionCompletedRow
                {
                    Course = course,
                    Type = course.IsCommon ? "Common" : course.IsInCurriculumOf(student.SpecializationId) ? "Track" : "Other track",
                    SemesterName = SemesterName(semesterById, entry.SemesterId),
                    Grade = string.IsNullOrWhiteSpace(entry.Grade) ? "-" : entry.Grade.Trim()
                });
            }

            // Remaining curriculum courses, with the first upcoming semester that offers each one.
            foreach (AdviserCourse course in curriculum.Where(c => eligibility.StateOf(c.Id) != AdviseeCourseState.Completed))
            {
                AdviseeCourseState state = eligibility.StateOf(course.Id);
                if (state == AdviseeCourseState.Failed)
                {
                    report.ToRetake.Add(course);
                }
                AdviserSemester next = upcoming.FirstOrDefault(s =>
                {
                    HashSet<Guid> offered;
                    return offerings != null && offerings.TryGetValue(s.Id, out offered) && offered.Contains(course.Id);
                });
                report.Remaining.Add(new ProgressionRemainingRow
                {
                    Course = course,
                    Type = course.IsCommon ? "Common" : "Track",
                    Status = state == AdviseeCourseState.Taking ? "In progress"
                        : state == AdviseeCourseState.Failed ? "Retake (failed)"
                        : "Not taken",
                    NextOffered = next == null ? NotScheduled : next.Name
                });
            }
            return report;
        }

        /// <summary>
        /// Short summary lines shown above the report tables.
        /// </summary>
        public List<string> SummaryLines()
        {
            return new List<string>
            {
                "Student: " + Student.GetFullName() + " (" + Student.StudentId + "), " + TrackName + " track",
                "Progress: " + Percent.ToString(CultureInfo.InvariantCulture) + "% of the curriculum ("
                    + CompletedCount + " of " + CurriculumCount + " courses completed, " + InProgressCount + " in progress)",
                "Common courses: " + CommonCompleted + " of " + CommonTotal + " completed.  Track courses: "
                    + TrackCompleted + " of " + TrackTotal + " completed.",
                "Failed, to retake: " + (ToRetake.Count == 0 ? "none" : string.Join(", ", ToRetake.Select(c => c.Code)))
            };
        }

        private static DateTime SemesterStart(IDictionary<Guid, AdviserSemester> semesters, Guid semesterId)
        {
            AdviserSemester semester;
            return semesters.TryGetValue(semesterId, out semester) ? semester.StartDate : DateTime.MinValue;
        }

        private static string SemesterName(IDictionary<Guid, AdviserSemester> semesters, Guid semesterId)
        {
            AdviserSemester semester;
            return semesters.TryGetValue(semesterId, out semester) ? semester.Name : "-";
        }
    }
}
