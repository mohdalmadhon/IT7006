using App.Models;

namespace App.Rules
{
    /// <summary>
    /// Strategy interface: each kind of course requisite is checked by its own class.
    /// </summary>
    public interface IRequisiteRule
    {
        RequisiteType Type { get; }

        /// <summary>
        /// Checks one requisite for the student described by the context.
        /// </summary>
        RequisiteCheck Check(CourseRequisite requisite, EligibilityContext context);
    }
}
