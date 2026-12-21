using App.Data;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using AdviserModel = App.Models.Adviser;

namespace App.Forms.Adviser
{
    // Main window for advisers, with pages for advisees, recommendations, plan reviews and reports
    public class AdviserDashboard : DashboardShell
    {
        private const int ReviewPlansIndex = 3;

        private readonly string adviserId;

        public AdviserDashboard(AdviserModel adviser)
            : base(adviser, "Adviser")
        {
            adviserId = adviser.AdviserId;
            AddPage("⌂", "Dashboard", "Good to see you, " + adviser.FirstName,
                "Adviser · " + adviser.AdviserId, () => new AdviserHomePage(adviser, Navigate));
            AddPage("◉", "My Advisees", "My Advisees", null,
                () => new MyAdviseesPage(adviser));
            AddPage("★", "Recommend Courses", "Recommend Courses", null,
                () => new RecommendCoursesPage(adviser));
            AddPage("✎", "Review Plans", "Review Plans", null,
                () => new ReviewPlansPage(adviser, RefreshReviewBadge));
            AddPage("▥", "Reports", "Reports", null,
                () => new ReportsPage(adviser));
            AddPage("⚙", "Settings", "Settings", null,
                () => new SettingsPage(adviser));

            SetChip(SemesterChip.ForToday());
            RefreshReviewBadge();
        }

        public void RefreshReviewBadge()
        {
            try
            {
                SetBadge(ReviewPlansIndex, new CoursePlanRepository().GetPendingByAdviser(adviserId).Count);
            }
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Loading plans to review");
            }
        }
    }
}
