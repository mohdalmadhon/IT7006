using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Rules
{
    /// <summary>
    /// Context class of the Strategy pattern: runs every requisite rule for a course and combines the results.
    /// </summary>
    public class EligibilityValidator
    {
        private readonly Dictionary<RequisiteType, IRequisiteRule> rules = new Dictionary<RequisiteType, IRequisiteRule>();

        /// <summary>
        /// Creates a validator with the default rules: prerequisites and corequisites.
        /// </summary>
        public EligibilityValidator()
            : this(new PrerequisiteRule(), new CorequisiteRule())
        {
        }

        /// <summary>
        /// Creates a validator with a custom set of rules, so new rule types can be added without changing this class.
        /// </summary>
        public EligibilityValidator(params IRequisiteRule[] requisiteRules)
        {
            foreach (IRequisiteRule rule in requisiteRules ?? new IRequisiteRule[0])
            {
                rules[rule.Type] = rule;
            }
        }

        /// <summary>
        /// Checks whether one course can be taken, optionally skipping corequisites (used for course listings).
        /// </summary>
        public EligibilityResult Evaluate(Course course, EligibilityContext context, bool includeCorequisites)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            // A course that is already passed or being taken now cannot be chosen again.
            if (context.HasCompleted(course.Id))
            {
                return new EligibilityResult(course, "You have already completed " + course.Code + ".", null);
            }
            if (context.IsTaking(course.Id))
            {
                return new EligibilityResult(course, "You are taking " + course.Code + " this semester.", null);
            }

            // Ask the matching strategy (PrerequisiteRule or CorequisiteRule) to check each requisite.
            List<RequisiteCheck> checks = new List<RequisiteCheck>();
            foreach (CourseRequisite requisite in course.Requisites.Where(r => r.RequiredCourse != null))
            {
                // Course listings skip corequisites, because they can be met by adding the course to the same plan.
                if (requisite.Type == RequisiteType.Corequisite && !includeCorequisites)
                {
                    continue;
                }
                IRequisiteRule rule;
                if (rules.TryGetValue(requisite.Type, out rule))
                {
                    checks.Add(rule.Check(requisite, context));
                }
            }
            return new EligibilityResult(course, null, checks);
        }

        /// <summary>
        /// Checks a list of courses and returns one result per course.
        /// </summary>
        public List<EligibilityResult> EvaluateAll(IEnumerable<Course> courses, EligibilityContext context, bool includeCorequisites)
        {
            return (courses ?? Enumerable.Empty<Course>())
                .Select(c => Evaluate(c, context, includeCorequisites))
                .ToList();
        }

        /// <summary>
        /// Checks every course in a plan together, so corequisites in the same plan count as met.
        /// </summary>
        public List<EligibilityResult> CheckPlan(IEnumerable<Course> plannedCourses, EligibilityContext context)
        {
            List<Course> planned = (plannedCourses ?? Enumerable.Empty<Course>()).ToList();
            // c.Id)); => Treat the whole plan as one selection so a corequisite chosen in the same plan counts as met.
            EligibilityContext withPlan = context.WithPlan(planned.Select(c => c.Id));
            return EvaluateAll(planned, withPlan, true);
        }
    }
}
