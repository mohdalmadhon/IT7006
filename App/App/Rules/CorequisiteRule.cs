using App.Models;

namespace App.Rules
{
    public class CorequisiteRule : IRequisiteRule
    {
        public RequisiteType Type
        {
            get { return RequisiteType.Corequisite; }
        }

        public RequisiteCheck Check(CourseRequisite requisite, EligibilityContext context)
        {
            Course required = requisite.RequiredCourse;
            string name = required.Code + " " + required.Name;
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
