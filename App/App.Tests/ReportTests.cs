using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;
using App.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    /// <summary>
    /// Tests for the GPA, progression and plan status reports.
    /// </summary>
    [TestClass]
    public class ReportTests
    {
        private static readonly Guid DatabaseTrack = Guid.NewGuid();

        /// <summary>
        /// Creates a test course, optionally in a track.
        /// </summary>
        private static Course NewCourse(string code, Guid? track = null)
        {
            return new Course { Id = Guid.NewGuid(), Code = code, Name = code, SpecializationId = track };
        }

        /// <summary>
        /// Creates a test enrollment with a status and grade.
        /// </summary>
        private static Enrollment Took(Course course, EnrollmentStatus status, string grade, string studentId = "202301234")
        {
            return new Enrollment
            {
                StudentId = studentId,
                Course = course,
                Status = status,
                Grade = grade,
                Semester = new Semester { Year = 2025, SemesterNumber = 1, StartDate = new DateTime(2025, 1, 26) }
            };
        }

        /// <summary>
        /// Checks GradePoints: maps letter grades.
        /// </summary>
        [TestMethod]
        public void GradePoints_MapsLetterGrades()
        {
            Assert.AreEqual(4.0, ProgressionReport.GradePoints("A"));
            Assert.AreEqual(3.33, ProgressionReport.GradePoints("b+"));
            Assert.AreEqual(0.0, ProgressionReport.GradePoints("F"));
            Assert.IsNull(ProgressionReport.GradePoints(null));
        }

        /// <summary>
        /// Checks CalculateGpa: averages graded courses including fails.
        /// </summary>
        [TestMethod]
        public void CalculateGpa_AveragesGradedCoursesIncludingFails()
        {
            Course a = NewCourse("IT5001");
            Course b = NewCourse("IT5004");
            Course c = NewCourse("IT6005");
            Course d = NewCourse("IT6001");

            double? gpa = ProgressionReport.CalculateGpa(new[]
            {
                Took(a, EnrollmentStatus.Completed, "A"),
                Took(b, EnrollmentStatus.Completed, "B"),
                Took(c, EnrollmentStatus.Failed, "F"),
                Took(d, EnrollmentStatus.InProgress, null)
            });

            Assert.AreEqual(2.33, gpa);
        }

        /// <summary>
        /// Checks CalculateGpa: is null without grades.
        /// </summary>
        [TestMethod]
        public void CalculateGpa_IsNullWithoutGrades()
        {
            Assert.IsNull(ProgressionReport.CalculateGpa(new Enrollment[0]));
        }

        /// <summary>
        /// Checks SemesterName: alternates spring and fall.
        /// </summary>
        [TestMethod]
        public void SemesterName_AlternatesSpringAndFall()
        {
            Assert.AreEqual("Spring 2027", ProgressionReport.SemesterName(2027, 1, 0));
            Assert.AreEqual("Fall 2027", ProgressionReport.SemesterName(2027, 1, 1));
            Assert.AreEqual("Spring 2028", ProgressionReport.SemesterName(2027, 1, 2));
            Assert.AreEqual("Spring 2028", ProgressionReport.SemesterName(2027, 2, 1));
        }

        /// <summary>
        /// Checks Build: places chained courses in later semesters.
        /// </summary>
        [TestMethod]
        public void Build_PlacesChainedCoursesInLaterSemesters()
        {
            Course database1 = NewCourse("IT6002", DatabaseTrack);
            Course database2 = NewCourse("IT7002", DatabaseTrack);
            Course administration = NewCourse("IT7041", DatabaseTrack);
            database2.Requisites.Add(new CourseRequisite { RequiredCourse = database1, Type = RequisiteType.Prerequisite });
            administration.Requisites.Add(new CourseRequisite { RequiredCourse = database2, Type = RequisiteType.Prerequisite });

            ProgressionReport report = ProgressionReport.Build(DatabaseTrack, new[] { database1, database2, administration },
                new[] { Took(database1, EnrollmentStatus.Completed, "A") }, 2027, 1);

            Assert.AreEqual("Spring 2027", report.Remaining.Single(r => r.Course == database2).Earliest);
            Assert.AreEqual("Fall 2027", report.Remaining.Single(r => r.Course == administration).Earliest);
            Assert.AreEqual("Jan 2028", report.ExpectedGraduation);
            Assert.AreEqual(1, report.TrackDone);
            Assert.AreEqual(3, report.TrackTotal);
        }

        /// <summary>
        /// Checks Build: uses course load when there is no chain.
        /// </summary>
        [TestMethod]
        public void Build_UsesCourseLoadWhenThereIsNoChain()
        {
            List<Course> courses = Enumerable.Range(0, 7).Select(i => NewCourse("IT50" + i.ToString("00"))).ToList();

            ProgressionReport report = ProgressionReport.Build(DatabaseTrack, courses, new Enrollment[0], 2027, 1);

            Assert.AreEqual(7, report.Remaining.Count);
            Assert.AreEqual("Jan 2028", report.ExpectedGraduation);
            Assert.AreEqual(0, report.Percent);
        }

        /// <summary>
        /// Checks Build: reports completed when nothing is left.
        /// </summary>
        [TestMethod]
        public void Build_ReportsCompletedWhenNothingIsLeft()
        {
            Course only = NewCourse("IT5001");

            ProgressionReport report = ProgressionReport.Build(DatabaseTrack, new[] { only },
                new[] { Took(only, EnrollmentStatus.Completed, "A") }, 2027, 1);

            Assert.AreEqual("Completed", report.ExpectedGraduation);
            Assert.AreEqual(100, report.Percent);
        }

        /// <summary>
        /// Checks PlanStatus: counts each status and missing plans.
        /// </summary>
        [TestMethod]
        public void PlanStatus_CountsEachStatusAndMissingPlans()
        {
            Semester spring = new Semester { Id = Guid.NewGuid(), Year = 2027, SemesterNumber = 1 };
            Student fatima = new Student { StudentId = "1", FirstName = "Fatima", SpecializationId = DatabaseTrack };
            Student ali = new Student { StudentId = "2", FirstName = "Ali", SpecializationId = DatabaseTrack };
            Student maryam = new Student { StudentId = "3", FirstName = "Maryam", SpecializationId = DatabaseTrack };
            Course database2 = NewCourse("IT7002", DatabaseTrack);
            Course database1 = NewCourse("IT6002", DatabaseTrack);
            database2.Requisites.Add(new CourseRequisite { RequiredCourse = database1, Type = RequisiteType.Prerequisite });

            CoursePlan pending = new CoursePlan { Student = fatima, Semester = spring };
            pending.Courses.Add(database2);
            CoursePlan approved = new CoursePlan { Student = ali, Semester = spring, Status = PlanStatus.Approved };

            PlanStatusReport report = PlanStatusReport.Build(spring, new[] { fatima, ali, maryam }, new[] { pending, approved },
                new Enrollment[0], new[] { database1, database2 }, new Dictionary<Guid, string> { { DatabaseTrack, "Database" } });

            Assert.AreEqual(2, report.SubmittedCount);
            Assert.AreEqual(1, report.ApprovedCount);
            Assert.AreEqual(1, report.PendingCount);
            Assert.AreEqual(1, report.MissingCount);
            Assert.AreEqual(1, report.Rows.Single(r => r.Student == fatima).BlockedCourses);
            Assert.AreEqual("NOT SUBMITTED", report.Rows.Single(r => r.Student == maryam).StatusText);
        }
    }
}
