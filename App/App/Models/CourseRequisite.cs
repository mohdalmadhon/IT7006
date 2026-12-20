namespace App.Models
{
    /// <summary>
    /// A requisite rule linking a course to another course it depends on (PRE or CO).
    /// </summary>
    public class CourseRequisite
    {
        public Course RequiredCourse { get; set; }
        public RequisiteType Type { get; set; }
    }
}
