using App.Forms.Common;
using AdminModel = App.Models.Admin;

namespace App.Forms.Admin
{
    // Main window for administrators, with pages for users, catalog, advisees, offerings and specializations
    public class AdminDashboard : DashboardShell
    {
        public AdminDashboard(AdminModel admin)
            : base(admin, "Administrator")
        {
            AddPage("⌂", "Dashboard", "Administration", null,
                () => new AdminHomePage(Navigate));
            AddPage("◉", "User Accounts", "User Accounts", null,
                () => new UserAccountsPage(admin));
            AddPage("▦", "Course Catalog", "Course Catalog", null,
                () => new CourseCatalogPage());
            AddPage("⇄", "Assign Advisees", "Assign Advisees", null,
                () => new AssignAdviseesPage());
            AddPage("▣", "Course Offerings", "Course Offerings", null,
                () => new CourseOfferingsPage());
            AddPage("⌬", "Specializations", "Specializations & Curriculum", null,
                () => new SpecializationsPage());
            AddPage("⚙", "Settings", "Settings", null,
                () => new SettingsPage(admin));

            SetChip(SemesterChip.ForToday());
        }
    }
}
