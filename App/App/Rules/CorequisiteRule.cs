using App.Models;

namespace App.Rules
{
    /// <summary>
    /// Strategy for corequisite (CO) rules: the required course must be completed, in progress, or in the same plan.
    /// </summary>
    public class CorequisiteRule : IRequisiteRule
    {
        public RequisiteType Type
        {
            get { return RequisiteType.Corequisite; }
        }

        /// <summary>
        /// Checks one corequisite rule against the student's record and plan, and explains the result.
        /// </summary>
        public RequisiteCheck Check(CourseRequisite requisite, EligibilityContext context)
        {
            Course required = requisite.RequiredCourse;
            string name = required.Code + " " + required.Name;
            // A corequisite counts if it was taken before, is being taken now, or is in the same plan.
            if (context.HasCompleted(required.Id) || context.IsTaking(required.Id))
            {
                return new RequisiteCheck(requisite, true, name + " taken before");
            }
            if (context.IsPlanned(required.Id))
            {
                return new RequisiteCheck(requisite, true, name + " is in the same plan");
            }
            return new RequisiteCheck(requisite, false,
                name + " must be taken in the same semester (or completed before).");
        }
    }
}
