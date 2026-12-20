using App.Data;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using AdviserModel = App.Models.Adviser;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Main window for advisers, with pages for advisees, recommendations, plan reviews and reports.
    /// </summary>
    public class AdviserDashboard : DashboardShell
    {
        private const int ReviewPlansIndex = 3;

        private readonly string adviserId;

        /// <summary>
        /// Builds the adviser menu and pages.
        /// </summary>
        public AdviserDashboard(AdviserModel adviser)
            : base(adviser, "Adviser")
        {
            adviserId = adviser.AdviserId;
            AddPage("⌂", "Dashboard", "Good to see you, " + adviser.FirstName,
                "Adviser · " + adviser.AdviserId, () => new AdviserHomePage(adviser, Navigate));
            AddPage("◉", "My Advisees", "My Advisees", "Students assigned to you",
                () => new MyAdviseesPage(adviser));
            AddPage("★", "Recommend Courses", "Recommend Courses", "Eligible courses for an advisee",
                () => new RecommendCoursesPage(adviser));
            AddPage("✎", "Review Plans", "Review Plans", "Plans submitted by your advisees",
                () => new ReviewPlansPage(adviser, RefreshReviewBadge));
            AddPage("▥", "Reports", "Reports", "Progression and plan status reports",
                () => new ReportsPage(adviser));
            AddPage("⚙", "Settings", "Settings", "Appearance, account and keyboard shortcuts",
                () => new SettingsPage(adviser));

            SetChip(SemesterChip.ForToday());
            RefreshReviewBadge();
        }

        /// <summary>
        /// Updates the number of plans waiting for review shown next to "Review Plans".
        /// </summary>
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
