using App.Data;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using AdviserModel = App.Models.Adviser;

namespace App.Forms.Adviser
{
    public class AdviserDashboard : DashboardShell
    {
        private const int ReviewPlansPage = 3;
        private const string Owner = "adviser side (stage 2 to 4)";

        public AdviserDashboard(AdviserModel adviser)
            : base(adviser, "Adviser")
        {
            AddPage("⌂", "Dashboard", "Good to see you, " + adviser.FirstName,
                "Adviser · " + adviser.AdviserId, () => new AdviserHomePage(adviser));
            AddPage("◉", "My Advisees", "My Advisees", "Students assigned to you",
                () => NoticePage.ComingSoon("My Advisees", "stage 2", Owner));
            AddPage("★", "Recommend Courses", "Recommend Courses", "Eligible courses for an advisee",
                () => NoticePage.ComingSoon("Recommend Courses", "stage 3", Owner));
            AddPage("✎", "Review Plans", "Review Plans", "Plans submitted by your advisees",
                () => NoticePage.ComingSoon("Review Plans", "stage 3", Owner));
            AddPage("▥", "Reports", "Reports", "Progression and plan status reports",
                () => NoticePage.ComingSoon("Reports", "stage 4", Owner));

            SetChip(SemesterChip.ForToday());
            LoadReviewBadge(adviser.AdviserId);
        }

        private void LoadReviewBadge(string adviserId)
        {
            try
            {
                SetBadge(ReviewPlansPage, new CoursePlanRepository().GetPendingByAdviser(adviserId).Count);
            }
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Loading plans to review");
            }
        }
    }
}
