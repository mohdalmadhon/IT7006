using App.Forms.Common;
using AdminModel = App.Models.Admin;

namespace App.Forms.Admin
{
    public class AdminDashboard : DashboardShell
    {
        private const string OwnerText = "admin side (stage 2 and 3)";

        public AdminDashboard(AdminModel admin)
            : base(admin, "Administrator")
        {
            AddPage("⌂", "Dashboard", "Administration", "System overview",
                () => new AdminHomePage());
            AddPage("◉", "User Accounts", "User Accounts", "Students, advisers and administrators",
                () => new UserAccountsPage(admin));
            AddPage("▦", "Course Catalog", "Course Catalog", "Courses, specializations and requisite rules",
                () => NoticePage.ComingSoon("Course Catalog", "stage 2", OwnerText));
            AddPage("⇄", "Assign Advisees", "Assign Advisees", "Link students to a faculty adviser",
                () => NoticePage.ComingSoon("Assign Advisees", "stage 3", OwnerText));
            AddPage("▣", "Course Offerings", "Course Offerings", "Choose which courses run in a semester",
                () => NoticePage.ComingSoon("Course Offerings", "stage 3", OwnerText));
            AddPage("⌬", "Specializations", "Specializations & Curriculum", "Tracks and their curriculum flowchart",
                () => NoticePage.ComingSoon("Specializations", "stage 2", OwnerText));

            SetChip(SemesterChip.ForToday());
        }
    }
}
