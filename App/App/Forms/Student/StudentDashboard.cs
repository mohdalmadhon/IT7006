using App.Forms.Common;
using StudentModel = App.Models.Student;

namespace App.Forms.Student
{
    public class StudentDashboard : DashboardShell
    {
        private const string Owner = "student side (stage 2 and 3)";

        public StudentDashboard(StudentModel student)
            : base(student, "Student")
        {
            AddPage("⌂", "Dashboard", "Welcome back, " + student.FirstName,
                "Student · " + student.StudentId, () => new StudentHomePage(student));
            AddPage("▤", "Academic Record", "Academic Record", "All courses taken, with grades and semesters",
                () => NoticePage.ComingSoon("Academic Record", "stage 2", Owner));
            AddPage("◐", "Course Status", "Course Status", "Completed, in progress and pending courses",
                () => NoticePage.ComingSoon("Course Status", "stage 2", Owner));
            AddPage("✓", "Eligible Courses", "Eligible Courses", "Courses you can take next semester",
                () => NoticePage.ComingSoon("Eligible Courses", "stage 3", Owner));
            AddPage("✎", "Course Plan", "Course Plan", "Pick your courses and send them to your adviser",
                () => NoticePage.ComingSoon("Course Plan", "stage 3", Owner));
            AddPage("☰", "My Plans", "My Plans", "Decisions and remarks from your adviser",
                () => NoticePage.ComingSoon("My Plans", "stage 3", Owner));

            SetChip(SemesterChip.ForToday());
        }
    }
}
