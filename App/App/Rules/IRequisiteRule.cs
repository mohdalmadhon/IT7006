using App.Models;

namespace App.Rules
{
    public interface IRequisiteRule
    {
        RequisiteType Type { get; }

        RequisiteCheck Check(CourseRequisite requisite, EligibilityContext context);
    }
}
