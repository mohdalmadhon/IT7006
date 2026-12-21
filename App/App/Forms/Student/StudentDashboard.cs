using App.Forms.Common;
using StudentModel = App.Models.Student;

namespace App.Forms.Student
{
    // Main window for students, with pages for record, status, eligible courses and plans
    public class StudentDashboard : DashboardShell
    {
        private const int CoursePlanIndex = 4;
        private const int MyPlansIndex = 5;

        public StudentDashboard(StudentModel student)
            : base(student, "Student")
        {
            AddPage("⌂", "Dashboard", "Welcome back, " + student.FirstName,
                "Student · " + student.StudentId, () => new StudentHomePage(student, Navigate));
            AddPage("▤", "Academic Record", "Academic Record", null,
                () => new AcademicRecordPage(student));
            AddPage("◐", "Course Status", "Course Status", null,
                () => new CourseStatusPage(student));
            AddPage("✓", "Eligible Courses", "Eligible Courses", null,
                () => new EligibleCoursesPage(student));
            AddPage("✎", "Course Plan", "Course Plan", null,
                () => new CoursePlanPage(student, () => Navigate(MyPlansIndex)));
            AddPage("☰", "My Plans", "My Plans", null,
                () => new MyPlansPage(student, () => Navigate(CoursePlanIndex)));
            AddPage("⚙", "Settings", "Settings", null,
                () => new SettingsPage(student));

            SetChip(SemesterChip.ForToday());
        }
    }
}
