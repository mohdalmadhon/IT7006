using System;
using System.Collections.Generic;
using App.Models;
using App.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    // Tests for checking requisite rules before they are saved
    [TestClass]
    public class RequisiteValidatorTests
    {
        private Course database1;
        private Course database2;
        private Course warehousing;
        private List<Course> all;

        [TestInitialize]
        public void SetUp()
        {
            database1 = new Course { Id = Guid.NewGuid(), Code = "IT6002", Name = "Database 1" };
            database2 = new Course { Id = Guid.NewGuid(), Code = "IT7002", Name = "Database 2" };
            warehousing = new Course { Id = Guid.NewGuid(), Code = "IT7003", Name = "Data Warehousing" };
            database2.Requisites.Add(new CourseRequisite { RequiredCourse = database1, Type = RequisiteType.Prerequisite });
            warehousing.Requisites.Add(new CourseRequisite { RequiredCourse = database2, Type = RequisiteType.Corequisite });
            all = new List<Course> { database1, database2, warehousing };
        }

        [TestMethod]
        public void Check_AllowsANewRequisite()
        {
            Assert.IsNull(RequisiteValidator.Check(warehousing, database1, warehousing.Requisites, all));
        }

        [TestMethod]
        public void Check_RejectsMissingCourse()
        {
            Assert.IsNotNull(RequisiteValidator.Check(warehousing, null, warehousing.Requisites, all));
        }

        [TestMethod]
        public void Check_RejectsTheCourseItself()
        {
            StringAssert.Contains(RequisiteValidator.Check(warehousing, warehousing, warehousing.Requisites, all), "itself");
        }

        [TestMethod]
        public void Check_RejectsADuplicate()
        {
            StringAssert.Contains(RequisiteValidator.Check(warehousing, database2, warehousing.Requisites, all), "already a requisite");
        }

        [TestMethod]
        public void Check_RejectsADirectCycle()
        {
            StringAssert.Contains(RequisiteValidator.Check(database2, warehousing, database2.Requisites, all), "circular");
        }

        [TestMethod]
        public void Check_RejectsAnIndirectCycle()
        {
            StringAssert.Contains(RequisiteValidator.Check(database1, warehousing, database1.Requisites, all), "circular");
        }

        [TestMethod]
        public void Check_UsesTheDraftInsteadOfSavedRules()
        {
            List<CourseRequisite> draft = new List<CourseRequisite>();

            Assert.IsNull(RequisiteValidator.Check(warehousing, database2, draft, all));
        }
    }
}
