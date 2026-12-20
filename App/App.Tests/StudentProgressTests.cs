using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;
using App.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    /// <summary>
    /// Tests for sorting a student's curriculum into completed, in-progress and pending courses.
    /// </summary>
    [TestClass]
    public class StudentProgressTests
    {
        private static readonly Guid DatabaseTrack = Guid.NewGuid();
        private static readonly Guid NetworkingTrack = Guid.NewGuid();

        /// <summary>
        /// Creates a test course, optionally in a track.
        /// </summary>
        private static Course NewCourse(string code, Guid? track = null)
        {
            return new Course { Id = Guid.NewGuid(), Code = code, Name = code, SpecializationId = track };
        }

        /// <summary>
        /// Creates a test enrollment with a status and year.
        /// </summary>
        private static Enrollment Take(Course course, EnrollmentStatus status, int year)
        {
            return new Enrollment
            {
                Course = course,
                Status = status,
                Semester = new Semester { Year = year, SemesterNumber = 2, StartDate = new DateTime(year, 9, 1) }
            };
        }

        /// <summary>
        /// Checks CurriculumFor: includes core and own track only.
        /// </summary>
        [TestMethod]
        public void CurriculumFor_IncludesCoreAndOwnTrackOnly()
        {
            Course core = NewCourse("IT5001");
            Course database = NewCourse("IT6002", DatabaseTrack);
            Course networking = NewCourse("IT7021", NetworkingTrack);

            List<Course> curriculum = StudentProgress.CurriculumFor(DatabaseTrack, new[] { networking, database, core });

            CollectionAssert.AreEqual(new[] { core, database }, curriculum);
        }

        /// <summary>
        /// Checks Calculate: sorts courses into completed in progress and pending.
        /// </summary>
        [TestMethod]
        public void Calculate_SortsCoursesIntoCompletedInProgressAndPending()
        {
            Course done = NewCourse("IT5001");
            Course current = NewCourse("IT6001");
            Course untouched = NewCourse("IT7002");

            StudentProgress progress = StudentProgress.Calculate(
                new[] { done, current, untouched },
                new[] { Take(done, EnrollmentStatus.Completed, 2024), Take(current, EnrollmentStatus.InProgress, 2026) });

            Assert.AreEqual(1, progress.CompletedCount);
            Assert.AreEqual(1, progress.InProgressCount);
            Assert.AreEqual(1, progress.PendingCount);
            Assert.AreEqual(33, progress.Percent);
        }

        /// <summary>
        /// Checks Calculate: failed course is pending retake.
        /// </summary>
        [TestMethod]
        public void Calculate_FailedCourseIsPendingRetake()
        {
            Course web = NewCourse("IT6005");

            StudentProgress progress = StudentProgress.Calculate(new[] { web }, new[] { Take(web, EnrollmentStatus.Failed, 2025) });

            CourseProgressItem item = progress.Items.Single();
            Assert.AreEqual(CourseProgress.Pending, item.Progress);
            Assert.IsTrue(item.IsRetake);
            Assert.AreEqual(1, progress.Failed.Count);
        }

        /// <summary>
        /// Checks Calculate: pass after fail counts as completed.
        /// </summary>
        [TestMethod]
        public void Calculate_PassAfterFailCountsAsCompleted()
        {
            Course web = NewCourse("IT6005");

            StudentProgress progress = StudentProgress.Calculate(new[] { web }, new[]
            {
                Take(web, EnrollmentStatus.Failed, 2025),
                Take(web, EnrollmentStatus.Completed, 2026)
            });

            Assert.AreEqual(CourseProgress.Completed, progress.Items.Single().Progress);
            Assert.IsFalse(progress.Items.Single().IsRetake);
        }

        /// <summary>
        /// Checks Calculate: empty curriculum gives zero percent.
        /// </summary>
        [TestMethod]
        public void Calculate_EmptyCurriculumGivesZeroPercent()
        {
            StudentProgress progress = StudentProgress.Calculate(new Course[0], null);

            Assert.AreEqual(0, progress.CurriculumCount);
            Assert.AreEqual(0, progress.Percent);
        }
    }
}
