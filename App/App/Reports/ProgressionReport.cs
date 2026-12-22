using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;
using App.Services;

namespace App.Reports
{
    public class ProgressionCompletedRow
    {
        public AdviserCourse Course { get; set; }

        // Common, Track, or Other track for a course outside the student's curriculum
        public string Type { get; set; }

        public string SemesterName { get; set; }

        public string Grade { get; set; }
    }

    public class ProgressionRemainingRow
    {
        public AdviserCourse Course { get; set; }

        public string Type { get; set; }

        public string Status { get; set; }

        // first upcoming semester that offers the course
        public string NextOffered { get; set; }
    }

    /// <summary>
    /// Progression report (screen 14): one advisee's progress through their curriculum, which is
    /// the common courses plus the courses of their track. It only counts courses, because the
    /// project has no GPA, credit, graduation or elective rules.
    /// </summary>
    public class ProgressionReport
    {
        public Student Student { get; private set; }

        public string TrackName { get; private set; }

        public int CurriculumCount { get; private set; }

        public int CompletedCount { get; private set; }

        public int InProgressCount { get; private set; }

        public int Percent { get; private set; }

        public int CommonTotal { get; private set; }

        public int CommonCompleted { get; private set; }

        public int TrackTotal { get; private set; }

        public int TrackCompleted { get; private set; }

        public List<ProgressionCompletedRow> Completed { get; private set; }

        public List<ProgressionRemainingRow> Remaining { get; private set; }

        public List<AdviserCourse> ToRetake { get; private set; }

        /// <summary>
        /// Builds the report for one student from their enrollments. Semesters starting after
        /// today count as upcoming for the "next offered" column.
        /// </summary>
        public static ProgressionReport Build(Student student, string trackName, List<AdviserCourse> courses,
            IEnumerable<AdviseeRecordEntry> studentRecord, List<AdviserSemester> semesters,
            Dictionary<Guid, HashSet<Guid>> offerings, DateTime today)
        {
            List<AdviseeRecordEntry> record = studentRecord.ToList();
            Dictionary<Guid, AdviserCourse> courseById = courses.ToDictionary(c => c.Id);
            Dictionary<Guid, AdviserSemester> semesterById = semesters.ToDictionary(s => s.Id);
            List<AdviserSemester> upcoming = semesters
                .Where(s => s.StartDate.Date > today.Date)
                .OrderBy(s => s.StartDate)
                .ToList();

            AdviserEligibility eligibility = new AdviserEligibility(courses, record);
            List<AdviserCourse> curriculum = courses
                .Where(c => c.IsInCurriculumOf(student.SpecializationId))
                .OrderBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
                .ToList();
            List<AdviserCourse> passed = curriculum.Where(c => eligibility.StateOf(c.Id) == AdviseeCourseState.Completed).ToList();

            ProgressionReport report = new ProgressionReport
            {
                Student = student,
                TrackName = trackName,
                CurriculumCount = curriculum.Count,
                CompletedCount = passed.Count,
                InProgressCount = curriculum.Count(c => eligibility.StateOf(c.Id) == AdviseeCourseState.Taking),
                CommonTotal = curriculum.Count(c => c.IsCommon),
                CommonCompleted = passed.Count(c => c.IsCommon),
                TrackTotal = curriculum.Count(c => !c.IsCommon),
                TrackCompleted = passed.Count(c => !c.IsCommon),
                Percent = curriculum.Count == 0 ? 0 : (int)Math.Round(passed.Count * 100.0 / curriculum.Count, MidpointRounding.AwayFromZero),
                Completed = new List<ProgressionCompletedRow>(),
                Remaining = new List<ProgressionRemainingRow>(),
                ToRetake = new List<AdviserCourse>()
            };

            // each completed course once, with the semester and grade it was passed in, oldest first
            foreach (AdviseeRecordEntry entry in record
                .Where(r => r.Status == EnrollmentStatus.Completed && courseById.ContainsKey(r.CourseId))
                .GroupBy(r => r.CourseId)
                .Select(g => g.OrderByDescending(r => SemesterStart(semesterById, r.SemesterId)).First())
                .OrderBy(r => SemesterStart(semesterById, r.SemesterId))
                .ThenBy(r => courseById[r.CourseId].Code, StringComparer.OrdinalIgnoreCase))
            {
                AdviserCourse course = courseById[entry.CourseId];
                AdviserSemester semester;
                semesterById.TryGetValue(entry.SemesterId, out semester);
                report.Completed.Add(new ProgressionCompletedRow
                {
                    Course = course,
                    Type = course.IsCommon ? "Common" : course.IsInCurriculumOf(student.SpecializationId) ? "Track" : "Other track",
                    SemesterName = semester == null ? "-" : semester.Name,
                    Grade = string.IsNullOrEmpty(entry.Grade) ? "-" : entry.Grade
                });
            }

            foreach (AdviserCourse course in curriculum.Where(c => eligibility.StateOf(c.Id) != AdviseeCourseState.Completed))
            {
                AdviseeCourseState state = eligibility.StateOf(course.Id);
                if (state == AdviseeCourseState.Failed)
                {
                    report.ToRetake.Add(course);
                }
                AdviserSemester next = upcoming.FirstOrDefault(s => offerings.ContainsKey(s.Id) && offerings[s.Id].Contains(course.Id));
                report.Remaining.Add(new ProgressionRemainingRow
                {
                    Course = course,
                    Type = course.IsCommon ? "Common" : "Track",
                    Status = RemainingStatus(state),
                    NextOffered = next == null ? "Not scheduled" : next.Name
                });
            }
            return report;
        }

        /// <summary>
        /// The summary lines shown above the two tables.
        /// </summary>
        public List<string> SummaryLines()
        {
            return new List<string>
            {
                "Student: " + Student.GetFullName() + " (" + Student.StudentId + "), " + TrackName + " track",
                "Progress: " + Percent + "% of the curriculum (" + CompletedCount + " of " + CurriculumCount
                    + " courses completed, " + InProgressCount + " in progress)",
                "Common courses: " + CommonCompleted + " of " + CommonTotal + " completed.  Track courses: "
                    + TrackCompleted + " of " + TrackTotal + " completed.",
                "Failed, to retake: " + (ToRetake.Count == 0 ? "none" : string.Join(", ", ToRetake.Select(c => c.Code)))
            };
        }

        private static string RemainingStatus(AdviseeCourseState state)
        {
            switch (state)
            {
                case AdviseeCourseState.Taking:
                    return "In progress";
                case AdviseeCourseState.Pending:
                    return "Pending";
                case AdviseeCourseState.Failed:
                    return "Retake (failed)";
                default:
                    return "Not taken";
            }
        }

        private static DateTime SemesterStart(Dictionary<Guid, AdviserSemester> semesters, Guid semesterId)
        {
            AdviserSemester semester;
            return semesters.TryGetValue(semesterId, out semester) ? semester.StartDate : DateTime.MinValue;
        }
    }
}
