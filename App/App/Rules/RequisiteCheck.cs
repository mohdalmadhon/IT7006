using App.Models;

namespace App.Rules
{
    /// <summary>
    /// The result of checking a single requisite: the rule, whether it is met and a message for the user.
    /// </summary>
    public class RequisiteCheck
    {
        /// <summary>
        /// Creates the result of checking one requisite.
        /// </summary>
        public RequisiteCheck(CourseRequisite requisite, bool isMet, string message)
        {
            Requisite = requisite;
            IsMet = isMet;
            Message = message ?? string.Empty;
        }

        public CourseRequisite Requisite { get; }

        public bool IsMet { get; }

        public string Message { get; }

        public Course RequiredCourse
        {
            get { return Requisite == null ? null : Requisite.RequiredCourse; }
        }
    }
}
