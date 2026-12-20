using System;
using System.Collections.Generic;
using App.Models;
using App.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    /// <summary>
    /// Tests for placing curriculum courses in year columns.
    /// </summary>
    [TestClass]
    public class CurriculumLayoutTests
    {
        /// <summary>
        /// Creates a test course with the given code.
        /// </summary>
        private static Course NewCourse(string code)
        {
            return new Course { Id = Guid.NewGuid(), Code = code, Name = code };
        }

        /// <summary>
        /// Adds a requisite rule between two test courses.
        /// </summary>
        private static void Require(Course course, Course required, RequisiteType type)
        {
            course.Requisites.Add(new CourseRequisite { RequiredCourse = required, Type = type });
        }

        /// <summary>
        /// Checks AssignYears: prerequisites move acourse one year later.
        /// </summary>
        [TestMethod]
        public void AssignYears_PrerequisitesMoveACourseOneYearLater()
        {
            Course programming1 = NewCourse("IT5004");
            Course database1 = NewCourse("IT6002");
            Course database2 = NewCourse("IT7002");
            Require(database1, programming1, RequisiteType.Prerequisite);
            Require(database2, database1, RequisiteType.Prerequisite);

            Dictionary<Guid, int> years = CurriculumLayout.AssignYears(new[] { programming1, database1, database2 });

            Assert.AreEqual(1, years[programming1.Id]);
            Assert.AreEqual(2, years[database1.Id]);
            Assert.AreEqual(3, years[database2.Id]);
        }

        /// <summary>
        /// Checks AssignYears: corequisites stay in the same year.
        /// </summary>
        [TestMethod]
        public void AssignYears_CorequisitesStayInTheSameYear()
        {
            Course database2 = NewCourse("IT7002");
            Course warehousing = NewCourse("IT7003");
            Require(warehousing, database2, RequisiteType.Corequisite);

            Dictionary<Guid, int> years = CurriculumLayout.AssignYears(new[] { database2, warehousing });

            Assert.AreEqual(years[database2.Id], years[warehousing.Id]);
        }

        /// <summary>
        /// Checks AssignYears: caps long chains at the last year.
        /// </summary>
        [TestMethod]
        public void AssignYears_CapsLongChainsAtTheLastYear()
        {
            List<Course> chain = new List<Course>();
            for (int i = 0; i < 6; i++)
            {
                Course course = NewCourse("IT" + (5000 + i));
                if (i > 0)
                {
                    Require(course, chain[i - 1], RequisiteType.Prerequisite);
                }
                chain.Add(course);
            }

            Dictionary<Guid, int> years = CurriculumLayout.AssignYears(chain);

            Assert.AreEqual(CurriculumLayout.Years, years[chain[5].Id]);
        }

        /// <summary>
        /// Checks AssignYears: ignores requisites outside the curriculum.
        /// </summary>
        [TestMethod]
        public void AssignYears_IgnoresRequisitesOutsideTheCurriculum()
        {
            Course outside = NewCourse("IT7021");
            Course course = NewCourse("IT7031");
            Require(course, outside, RequisiteType.Prerequisite);

            Dictionary<Guid, int> years = CurriculumLayout.AssignYears(new[] { course });

            Assert.AreEqual(1, years[course.Id]);
        }
    }
}
