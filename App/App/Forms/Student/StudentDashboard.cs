using App.Forms.Common;
using StudentModel = App.Models.Student;

namespace App.Forms.Student
{
    public class StudentDashboard : DashboardShell
    {
        private const string OwnerText = "student side (stage 3)";

        public StudentDashboard(StudentModel student)
            : base(student, "Student")
        {
            AddPage("⌂", "Dashboard", "Welcome back, " + student.FirstName,
                "Student · " + student.StudentId, () => new StudentHomePage(student));
            AddPage("▤", "Academic Record", "Academic Record", "All courses taken, with grades and semesters",
                () => new AcademicRecordPage(student));
            AddPage("◐", "Course Status", "Course Status", "Completed, in progress and pending courses",
                () => new CourseStatusPage(student));
            AddPage("✓", "Eligible Courses", "Eligible Courses", "Courses you can take next semester",
                () => NoticePage.ComingSoon("Eligible Courses", "stage 3", OwnerText));
            AddPage("✎", "Course Plan", "Course Plan", "Pick your courses and send them to your adviser",
                () => NoticePage.ComingSoon("Course Plan", "stage 3", OwnerText));
            AddPage("☰", "My Plans", "My Plans", "Decisions and remarks from your adviser",
                () => NoticePage.ComingSoon("My Plans", "stage 3", OwnerText));

            SetChip(SemesterChip.ForToday());
        }
    }
}
