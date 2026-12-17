using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using App.Models;

namespace App.Services
{
    public class RemainingCourse
    {
        public Course Course { get; set; }
        public int SemesterOffset { get; set; }
        public string Earliest { get; set; }
    }

    public class ProgressionReport
    {
        public const int CoursesPerSemester = 5;

        public int CompletedCount { get; private set; }
        public int CurriculumCount { get; private set; }
        public int InProgressCount { get; private set; }
        public int Percent { get; private set; }
        public double? Gpa { get; private set; }
        public int CoreDone { get; private set; }
        public int CoreTotal { get; private set; }
        public int TrackDone { get; private set; }
        public int TrackTotal { get; private set; }
        public List<RemainingCourse> Remaining { get; private set; }
        public string ExpectedGraduation { get; private set; }
        public string GraduationNote { get; private set; }

        public static ProgressionReport Build(Guid specializationId, IEnumerable<Course> allCourses,
            IEnumerable<Enrollment> enrollments, int startYear, int startNumber)
        {
            List<Course> curriculum = StudentProgress.CurriculumFor(specializationId, allCourses ?? Enumerable.Empty<Course>());
            List<Enrollment> history = (enrollments ?? Enumerable.Empty<Enrollment>()).Where(e => e != null && e.Course != null).ToList();
            StudentProgress progress = StudentProgress.Calculate(curriculum, history);

            ProgressionReport report = new ProgressionReport
            {
                CompletedCount = progress.CompletedCount,
                CurriculumCount = progress.CurriculumCount,
                InProgressCount = progress.InProgressCount,
                Percent = progress.Percent,
                Gpa = CalculateGpa(history),
                CoreTotal = curriculum.Count(c => c.IsCore()),
                CoreDone = progress.Completed.Count(i => i.Course.IsCore()),
                TrackTotal = curriculum.Count(c => !c.IsCore()),
                TrackDone = progress.Completed.Count(i => !i.Course.IsCore())
            };

            List<Course> remaining = progress.Pending.Select(i => i.Course).ToList();
            Dictionary<Guid, int> offsets = EarliestOffsets(remaining);
            report.Remaining = remaining
                .Select(c => new RemainingCourse
                {
                    Course = c,
                    SemesterOffset = offsets[c.Id],
                    Earliest = SemesterName(startYear, startNumber, offsets[c.Id])
                })
                .OrderBy(r => r.SemesterOffset)
                .ThenBy(r => r.Course.Code)
                .ToList();

            if (remaining.Count == 0)
            {
                report.ExpectedGraduation = progress.InProgressCount > 0 ? "This semester" : "Completed";
                report.GraduationNote = progress.InProgressCount > 0 ? "after current courses" : "all courses done";
            }
            else
            {
                int byChain = offsets.Values.Max() + 1;
                int byLoad = (int)Math.Ceiling(remaining.Count / (double)CoursesPerSemester);
                int semesters = Math.Max(byChain, byLoad);
                report.ExpectedGraduation = GraduationMonth(startYear, startNumber, semesters - 1);
                report.GraduationNote = "estimate, " + CoursesPerSemester + " courses a semester";
            }
            return report;
        }

        public static double? CalculateGpa(IEnumerable<Enrollment> enrollments)
        {
            List<double> points = (enrollments ?? Enumerable.Empty<Enrollment>())
                .Where(e => e != null && (e.Status == EnrollmentStatus.Completed || e.Status == EnrollmentStatus.Failed))
                .Select(e => GradePoints(e.Grade))
                .Where(p => p.HasValue)
                .Select(p => p.Value)
                .ToList();
            if (points.Count == 0)
            {
                return null;
            }
            return Math.Round(points.Average(), 2);
        }

        public static double? GradePoints(string grade)
        {
            switch ((grade ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "A": return 4.0;
                case "A-": return 3.67;
                case "B+": return 3.33;
                case "B": return 3.0;
                case "B-": return 2.67;
                case "C+": return 2.33;
                case "C": return 2.0;
                case "C-": return 1.67;
                case "D+": return 1.33;
                case "D": return 1.0;
                case "F": return 0.0;
                default: return null;
            }
        }

        public static string SemesterName(int year, int number, int offset)
        {
            int index = (number - 1) + offset;
            int y = year + index / 2;
            return (index % 2 == 0 ? "Spring " : "Fall ") + y.ToString(CultureInfo.InvariantCulture);
        }

        public static string GraduationMonth(int year, int number, int offset)
        {
            int index = (number - 1) + offset;
            int y = year + index / 2;
            return index % 2 == 0
                ? "Jun " + y.ToString(CultureInfo.InvariantCulture)
                : "Jan " + (y + 1).ToString(CultureInfo.InvariantCulture);
        }

        private static Dictionary<Guid, int> EarliestOffsets(List<Course> remaining)
        {
            Dictionary<Guid, Course> byId = remaining.ToDictionary(c => c.Id);
            Dictionary<Guid, int> offsets = new Dictionary<Guid, int>();
            foreach (Course course in remaining)
            {
                OffsetOf(course, byId, offsets, new HashSet<Guid>());
            }
            return offsets;
        }

        private static int OffsetOf(Course course, Dictionary<Guid, Course> byId, Dictionary<Guid, int> offsets, HashSet<Guid> visiting)
        {
            int known;
            if (offsets.TryGetValue(course.Id, out known))
            {
                return known;
            }
            if (!visiting.Add(course.Id))
            {
                return 0;
            }

            int offset = 0;
            foreach (CourseRequisite requisite in course.Requisites)
            {
                Course required;
                if (requisite.RequiredCourse == null || !byId.TryGetValue(requisite.RequiredCourse.Id, out required))
                {
                    continue;
                }
                int requiredOffset = OffsetOf(required, byId, offsets, visiting);
                offset = Math.Max(offset, requisite.Type == RequisiteType.Prerequisite ? requiredOffset + 1 : requiredOffset);
            }

            visiting.Remove(course.Id);
            offsets[course.Id] = offset;
            return offset;
        }
    }
}
