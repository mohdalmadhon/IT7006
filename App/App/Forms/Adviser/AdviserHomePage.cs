using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Adviser home page: advisee counts, plans waiting for review and a list of advisees.
    /// </summary>
    public class AdviserHomePage : DashboardPage
    {
        /// <summary>
        /// Builds the adviser home page. The stat cards and card buttons use navigate to open other pages.
        /// </summary>
        public AdviserHomePage(AdviserModel adviser, Action<int> navigate)
        {
            CoursePlanRepository planRepository = new CoursePlanRepository();
            List<StudentModel> advisees = new UserRepository().GetStudentsByAdviser(adviser.AdviserId);
            List<CoursePlan> pending = planRepository.GetPendingByAdviser(adviser.AdviserId);
            Semester next = new SemesterRepository().GetNext();
            Dictionary<Guid, string> tracks = new SpecializationRepository().GetAll().ToDictionary(s => s.Id, s => s.Name);

            int approved = 0;
            int notSubmitted = 0;
            foreach (StudentModel advisee in advisees)
            {
                CoursePlan plan = next == null
                    ? null
                    : planRepository.GetByStudent(advisee.StudentId).FirstOrDefault(p => p.Semester.Id == next.Id);
                if (plan == null)
                {
                    notSubmitted++;
                }
                else if (plan.Status == PlanStatus.Approved)
                {
                    approved++;
                }
            }

            string cycle = next == null ? "next semester" : next.Name;
            AddStats(
                Stat("ADVISEES", advisees.Count.ToString(), "assigned to you", () => navigate(1)),
                Stat("PLANS TO REVIEW", pending.Count.ToString(), cycle, () => navigate(3)),
                Stat("APPROVED", approved.ToString(), cycle, () => navigate(4)),
                Stat("NOT SUBMITTED", notSubmitted.ToString(), "need a reminder", () => navigate(4)));

            CardPanel pendingCard = (CardPanel)BuildPendingCard(pending);
            pendingCard.SetAction("REVIEW PLANS  →", () => navigate(3));
            CardPanel adviseesCard = (CardPanel)BuildAdviseesCard(advisees, tracks);
            adviseesCard.SetAction("ALL ADVISEES  →", () => navigate(1));
            AddColumns(52f, pendingCard, adviseesCard);
        }

        /// <summary>
        /// Builds the card listing plans that are waiting for a decision.
        /// </summary>
        private static Control BuildPendingCard(List<CoursePlan> pending)
        {
            DataGridView grid = GridStyle.Create("Student", "Student ID", "Courses", "Submitted");
            GridStyle.UseMonoFont(grid, 1);
            grid.Columns[2].FillWeight = 50;
            foreach (CoursePlan plan in pending)
            {
                grid.Rows.Add(plan.Student.GetFullName(), plan.Student.StudentId, plan.Courses.Count, plan.SubmittedAt.ToString("d MMM yyyy"));
            }

            Panel body = new Panel { BackColor = Theme.Surface };
            body.Controls.Add(grid);
            if (pending.Count == 0)
            {
                body.Controls.Add(Spacer(16));
                body.Controls.Add(Alert(AlertKind.Info, "You're all caught up", "No course plans are waiting for your review."));
            }
            return Card("Plans waiting for you", body);
        }

        /// <summary>
        /// Builds the card listing the adviser's advisees with their track.
        /// </summary>
        private static Control BuildAdviseesCard(List<StudentModel> advisees, Dictionary<Guid, string> tracks)
        {
            DataGridView grid = GridStyle.Create("Student ID", "Name", "Track");
            GridStyle.UseMonoFont(grid, 0);
            foreach (StudentModel advisee in advisees)
            {
                string track;
                if (!tracks.TryGetValue(advisee.SpecializationId, out track))
                {
                    track = "-";
                }
                grid.Rows.Add(advisee.StudentId, advisee.GetFullName(), track);
            }
            return Card("My advisees", grid);
        }
    }
}
