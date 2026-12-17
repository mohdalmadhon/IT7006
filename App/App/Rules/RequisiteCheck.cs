using App.Models;

namespace App.Rules
{
    public class RequisiteCheck
    {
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
