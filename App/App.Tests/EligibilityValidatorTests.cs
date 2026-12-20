using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;
using App.Rules;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    /// <summary>
    /// Tests for the eligibility rules (Strategy pattern).
    /// </summary>
    [TestClass]
    public class EligibilityValidatorTests
    {
        private Course database1;
        private Course database2;
        private Course warehousing;
        private Course administration;
        private EligibilityValidator validator;

        /// <summary>
        /// Creates the validator and sample courses for each test.
        /// </summary>
        [TestInitialize]
        public void SetUp()
        {
            database1 = NewCourse("IT6002");
            database2 = NewCourse("IT7002");
            warehousing = NewCourse("IT7003");
            administration = NewCourse("IT7041");
            Require(database2, database1, RequisiteType.Prerequisite);
            Require(warehousing, database1, RequisiteType.Prerequisite);
            Require(warehousing, database2, RequisiteType.Corequisite);
            Require(administration, database2, RequisiteType.Prerequisite);
            validator = new EligibilityValidator();
        }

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
        /// Creates a test enrollment with the given status.
        /// </summary>
        private static Enrollment Took(Course course, EnrollmentStatus status)
        {
            return new Enrollment { Course = course, Status = status };
        }

        /// <summary>
        /// Checks Evaluate: prerequisite completed makes course eligible.
        /// </summary>
        [TestMethod]
        public void Evaluate_PrerequisiteCompletedMakesCourseEligible()
        {
            EligibilityContext context = new EligibilityContext(new[] { Took(database1, EnrollmentStatus.Completed) });

            Assert.IsTrue(validator.Evaluate(database2, context, true).IsEligible);
        }

        /// <summary>
        /// Checks Evaluate: missing prerequisite blocks course.
        /// </summary>
        [TestMethod]
        public void Evaluate_MissingPrerequisiteBlocksCourse()
        {
            EligibilityResult result = validator.Evaluate(administration, new EligibilityContext(null), true);

            Assert.IsFalse(result.IsEligible);
            Assert.IsFalse(result.PrerequisitesMet);
            Assert.AreSame(database2, result.Missing.Single().RequiredCourse);
        }

        /// <summary>
        /// Checks Evaluate: prerequisite in progress does not count.
        /// </summary>
        [TestMethod]
        public void Evaluate_PrerequisiteInProgressDoesNotCount()
        {
            EligibilityContext context = new EligibilityContext(new[] { Took(database1, EnrollmentStatus.InProgress) });

            EligibilityResult result = validator.Evaluate(database2, context, true);

            Assert.IsFalse(result.IsEligible);
            StringAssert.Contains(result.Summary, "still taking");
        }

        /// <summary>
        /// Checks Evaluate: failed prerequisite does not count.
        /// </summary>
        [TestMethod]
        public void Evaluate_FailedPrerequisiteDoesNotCount()
        {
            EligibilityContext context = new EligibilityContext(new[] { Took(database1, EnrollmentStatus.Failed) });

            Assert.IsFalse(validator.Evaluate(database2, context, true).IsEligible);
        }

        /// <summary>
        /// Checks Evaluate: corequisite can be skipped for listings.
        /// </summary>
        [TestMethod]
        public void Evaluate_CorequisiteCanBeSkippedForListings()
        {
            EligibilityContext context = new EligibilityContext(new[] { Took(database1, EnrollmentStatus.Completed) });

            Assert.IsTrue(validator.Evaluate(warehousing, context, false).IsEligible);
            Assert.IsFalse(validator.Evaluate(warehousing, context, true).IsEligible);
        }

        /// <summary>
        /// Checks Evaluate: corequisite in progress counts.
        /// </summary>
        [TestMethod]
        public void Evaluate_CorequisiteInProgressCounts()
        {
            EligibilityContext context = new EligibilityContext(new[]
            {
                Took(database1, EnrollmentStatus.Completed),
                Took(database2, EnrollmentStatus.InProgress)
            });

            Assert.IsTrue(validator.Evaluate(warehousing, context, true).IsEligible);
        }

        /// <summary>
        /// Checks Evaluate: completed course is not eligible again.
        /// </summary>
        [TestMethod]
        public void Evaluate_CompletedCourseIsNotEligibleAgain()
        {
            EligibilityContext context = new EligibilityContext(new[] { Took(database1, EnrollmentStatus.Completed) });

            EligibilityResult result = validator.Evaluate(database1, context, true);

            Assert.IsFalse(result.IsEligible);
            Assert.IsNotNull(result.BlockedReason);
        }

        /// <summary>
        /// Checks Evaluate: failed course can be retaken.
        /// </summary>
        [TestMethod]
        public void Evaluate_FailedCourseCanBeRetaken()
        {
            EligibilityContext context = new EligibilityContext(new[] { Took(database1, EnrollmentStatus.Failed) });

            Assert.IsTrue(validator.Evaluate(database1, context, true).IsEligible);
            Assert.IsTrue(context.HasFailed(database1.Id));
        }

        /// <summary>
        /// Checks CheckPlan: corequisite in the same plan is accepted.
        /// </summary>
        [TestMethod]
        public void CheckPlan_CorequisiteInTheSamePlanIsAccepted()
        {
            EligibilityContext context = new EligibilityContext(new[] { Took(database1, EnrollmentStatus.Completed) });

            List<EligibilityResult> results = validator.CheckPlan(new[] { database2, warehousing }, context);

            Assert.IsTrue(results.All(r => r.IsEligible));
        }

        /// <summary>
        /// Checks CheckPlan: corequisite missing from the plan is reported.
        /// </summary>
        [TestMethod]
        public void CheckPlan_CorequisiteMissingFromThePlanIsReported()
        {
            EligibilityContext context = new EligibilityContext(new[] { Took(database1, EnrollmentStatus.Completed) });

            EligibilityResult result = validator.CheckPlan(new[] { warehousing }, context).Single();

            Assert.IsTrue(result.PrerequisitesMet);
            Assert.IsFalse(result.CorequisitesMet);
        }

        /// <summary>
        /// Checks Validator: uses the rules it is given.
        /// </summary>
        [TestMethod]
        public void Validator_UsesTheRulesItIsGiven()
        {
            EligibilityValidator prerequisitesOnly = new EligibilityValidator(new PrerequisiteRule());
            EligibilityContext context = new EligibilityContext(new[] { Took(database1, EnrollmentStatus.Completed) });

            Assert.IsTrue(prerequisitesOnly.CheckPlan(new[] { warehousing }, context).Single().IsEligible);
        }
    }
}
