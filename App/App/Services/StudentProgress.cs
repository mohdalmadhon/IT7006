using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Services
{
    /// <summary>
    /// Where a course stands for a student: completed, in progress or pending.
    /// </summary>
    public enum CourseProgress
    {
        Completed,
        InProgress,
        Pending
    }

    /// <summary>
    /// One curriculum course with its progress for a student.
    /// </summary>
    public class CourseProgressItem
    {
        public Course Course { get; set; }
        public CourseProgress Progress { get; set; }
        public bool IsRetake { get; set; }
        public Enrollment LatestEnrollment { get; set; }
    }

    /// <summary>
    /// A student's progress through their specialization curriculum.
    /// </summary>
    public class StudentProgress
    {
        /// <summary>
        /// Creates the progress from the sorted course items and failed attempts.
        /// </summary>
        private StudentProgress(List<CourseProgressItem> items, List<Enrollment> failed)
        {
            Items = items;
            Failed = failed;
        }

        public List<CourseProgressItem> Items { get; }

        public List<Enrollment> Failed { get; }

        public List<CourseProgressItem> Completed
        {
            get { return Items.Where(i => i.Progress == CourseProgress.Completed).ToList(); }
        }

        public List<CourseProgressItem> InProgress
        {
            get { return Items.Where(i => i.Progress == CourseProgress.InProgress).ToList(); }
        }

        public List<CourseProgressItem> Pending
        {
            get { return Items.Where(i => i.Progress == CourseProgress.Pending).ToList(); }
        }

        public int CurriculumCount
        {
            get { return Items.Count; }
        }

        public int CompletedCount
        {
            get { return Items.Count(i => i.Progress == CourseProgress.Completed); }
        }

        public int InProgressCount
        {
            get { return Items.Count(i => i.Progress == CourseProgress.InProgress); }
        }

        public int PendingCount
        {
            get { return Items.Count(i => i.Progress == CourseProgress.Pending); }
        }

        public int Percent
        {
            get { return CurriculumCount == 0 ? 0 : (int)Math.Round(CompletedCount * 100.0 / CurriculumCount); }
        }

        /// <summary>
        /// Returns the core courses plus the courses of the given specialization.
        /// </summary>
        public static List<Course> CurriculumFor(Guid specializationId, IEnumerable<Course> allCourses)
        {
            return allCourses
                .Where(c => c.SpecializationId == null || c.SpecializationId == specializationId)
                .OrderBy(c => c.Code)
                .ToList();
        }

        /// <summary>
        /// Sorts the curriculum into completed, in-progress and pending courses using the student's enrollments.
        /// </summary>
        public static StudentProgress Calculate(IEnumerable<Course> curriculum, IEnumerable<Enrollment> enrollments)
        {
            List<Enrollment> mine = (enrollments ?? Enumerable.Empty<Enrollment>())
                .Where(e => e != null && e.Course != null)
                .ToList();

            List<CourseProgressItem> items = new List<CourseProgressItem>();
            foreach (Course course in (curriculum ?? Enumerable.Empty<Course>()).OrderBy(c => c.Code))
            {
                // All attempts at this course, newest first, so a retake after a fail is seen.
                List<Enrollment> attempts = mine
                    .Where(e => e.Course.Id == course.Id)
                    .OrderByDescending(e => e.Semester == null ? DateTime.MinValue : e.Semester.StartDate)
                    .ToList();

                CourseProgressItem item = new CourseProgressItem
                {
                    Course = course,
                    LatestEnrollment = attempts.FirstOrDefault()
                };

                // e.Status == EnrollmentStatus.Completed)) => Any pass counts as completed, even if an earlier attempt failed.
                if (attempts.Any(e => e.Status == EnrollmentStatus.Completed))
                {
                    item.Progress = CourseProgress.Completed;
                }
                else if (attempts.Any(e => e.Status == EnrollmentStatus.InProgress))
                {
                    item.Progress = CourseProgress.InProgress;
                }
                else
                {
                    item.Progress = CourseProgress.Pending;
                    // e.Status == EnrollmentStatus.Failed); => A failed course goes back to pending and is marked as a retake.
                    item.IsRetake = attempts.Any(e => e.Status == EnrollmentStatus.Failed);
                }
                items.Add(item);
            }

            List<Enrollment> failed = mine.Where(e => e.Status == EnrollmentStatus.Failed).ToList();
            return new StudentProgress(items, failed);
        }
    }
}
