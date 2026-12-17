using App.Models;

namespace App.Rules
{
    public class PrerequisiteRule : IRequisiteRule
    {
        public RequisiteType Type
        {
            get { return RequisiteType.Prerequisite; }
        }

        public RequisiteCheck Check(CourseRequisite requisite, EligibilityContext context)
        {
            Course required = requisite.RequiredCourse;
            string name = required.Code + " " + required.Name;
            if (context.HasCompleted(required.Id))
            {
                return new RequisiteCheck(requisite, true, name + " completed");
            }
            if (context.IsTaking(required.Id))
            {
                return new RequisiteCheck(requisite, false,
                    "You're still taking " + name + ". It must be completed before you can take this course.");
            }
            return new RequisiteCheck(requisite, false, "You must complete " + name + " before you can take this course.");
        }
    }
}
