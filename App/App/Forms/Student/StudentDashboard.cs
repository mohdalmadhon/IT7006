using App.Forms.Common;
using StudentModel = App.Models.Student;

namespace App.Forms.Student
{
    /// <summary>
    /// Main window for students, with pages for record, status, eligible courses and plans.
    /// </summary>
    public class StudentDashboard : DashboardShell
    {
        private const int CoursePlanIndex = 4;
        private const int MyPlansIndex = 5;

        /// <summary>
        /// Builds the student menu and pages.
        /// </summary>
        public StudentDashboard(StudentModel student)
            : base(student, "Student")
        {
            AddPage("⌂", "Dashboard", "Welcome back, " + student.FirstName,
                "Student · " + student.StudentId, () => new StudentHomePage(student, Navigate));
            AddPage("▤", "Academic Record", "Academic Record", "All courses taken, with grades and semesters",
                () => new AcademicRecordPage(student));
            AddPage("◐", "Course Status", "Course Status", "Completed, in progress and pending courses",
                () => new CourseStatusPage(student));
            AddPage("✓", "Eligible Courses", "Eligible Courses", "Courses you can take next semester",
                () => new EligibleCoursesPage(student));
            AddPage("✎", "Course Plan", "Course Plan", "Pick your courses and send them to your adviser",
                () => new CoursePlanPage(student, () => Navigate(MyPlansIndex)));
            AddPage("☰", "My Plans", "My Plans", "Decisions and remarks from your adviser",
                () => new MyPlansPage(student, () => Navigate(CoursePlanIndex)));
            AddPage("⚙", "Settings", "Settings", "Appearance, account and keyboard shortcuts",
                () => new SettingsPage(student));

            SetChip(SemesterChip.ForToday());
        }
    }
}
