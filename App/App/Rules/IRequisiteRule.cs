using App.Models;

namespace App.Rules
{
    // Strategy interface: each kind of course requisite is checked by its own class
    public interface IRequisiteRule
    {
        RequisiteType Type { get; }

        RequisiteCheck Check(CourseRequisite requisite, EligibilityContext context);
    }
}
