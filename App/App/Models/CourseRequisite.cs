namespace App.Models
{
    // A requisite rule linking a course to another course it depends on (PRE or CO)
    public class CourseRequisite
    {
        public Course RequiredCourse { get; set; }
        public RequisiteType Type { get; set; }
    }
}
