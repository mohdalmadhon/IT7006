using App.Forms.Common;
using AdminModel = App.Models.Admin;

namespace App.Forms.Admin
{
    /// <summary>
    /// Main window for administrators, with pages for users, catalog, advisees, offerings and specializations.
    /// </summary>
    public class AdminDashboard : DashboardShell
    {
        /// <summary>
        /// Builds the administrator menu and pages.
        /// </summary>
        public AdminDashboard(AdminModel admin)
            : base(admin, "Administrator")
        {
            AddPage("⌂", "Dashboard", "Administration", "System overview",
                () => new AdminHomePage(Navigate));
            AddPage("◉", "User Accounts", "User Accounts", "Students, advisers and administrators",
                () => new UserAccountsPage(admin));
            AddPage("▦", "Course Catalog", "Course Catalog", "Courses, specializations and requisite rules",
                () => new CourseCatalogPage());
            AddPage("⇄", "Assign Advisees", "Assign Advisees", "Link students to a faculty adviser",
                () => new AssignAdviseesPage());
            AddPage("▣", "Course Offerings", "Course Offerings", "Choose which courses run in a semester",
                () => new CourseOfferingsPage());
            AddPage("⌬", "Specializations", "Specializations & Curriculum", "Tracks and their curriculum flowchart",
                () => new SpecializationsPage());
            AddPage("⚙", "Settings", "Settings", "Appearance, account and keyboard shortcuts",
                () => new SettingsPage(admin));

            SetChip(SemesterChip.ForToday());
        }
    }
}
