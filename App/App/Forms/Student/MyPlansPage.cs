using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Student
{
    /// <summary>
    /// Lists the student's submitted plans with their status and the adviser's remarks.
    /// </summary>
    public class MyPlansPage : DashboardPage
    {
        private readonly Action revisePlan;
        private readonly List<CoursePlan> plans;
        private readonly string adviserName;
        private readonly CardPanel detailCard;
        private readonly Panel detailBody = new Panel { BackColor = Theme.Surface };

        /// <summary>
        /// Builds the page. revisePlan opens the course plan page to change a declined plan.
        /// </summary>
        public MyPlansPage(StudentModel student, Action revisePlan)
        {
            this.revisePlan = revisePlan;
            plans = new CoursePlanRepository().GetByStudent(student.StudentId);
            AdviserModel adviser = string.IsNullOrEmpty(student.AdviserId)
                ? null
                : new UserRepository().GetAll().OfType<AdviserModel>().FirstOrDefault(a => a.AdviserId == student.AdviserId);
            adviserName = adviser == null ? "your adviser" : adviser.GetFullName();

            if (plans.Count == 0)
            {
                Panel empty = new Panel { BackColor = Theme.Surface };
                empty.Controls.Add(Alert(AlertKind.Info, "You haven't submitted a plan yet",
                    "Pick your courses on the Course Plan page and send them to your adviser."));
                AddFill(Card(null, empty));
                return;
            }

            detailCard = Card("Plan", detailBody);
            DataGridView grid = GridStyle.Create("Semester", "Courses", "Submitted", "Status");
            grid.RowTemplate.Height = 46;
            GridStyle.UsePills(grid, 3);
            grid.Columns[1].FillWeight = 60;
            grid.Columns[3].FillWeight = 90;
            foreach (CoursePlan plan in plans)
            {
                int index = grid.Rows.Add(plan.Semester.Name, plan.Courses.Count, plan.SubmittedAt.ToString("d MMM yyyy"), StatusText(plan));
                grid.Rows[index].Tag = plan;
            }
            grid.SelectionChanged += (sender, e) =>
            {
                CoursePlan plan = grid.CurrentRow == null ? null : GridStyle.TagOf<CoursePlan>(grid.CurrentRow);
                if (plan != null)
                {
                    ShowPlan(plan);
                }
            };

            AddColumns(42f, Card("Submitted plans", grid), detailCard);
            ShowPlan(plans[0]);
        }

        /// <summary>
        /// Shows one plan's courses, status and remarks.
        /// </summary>
        private void ShowPlan(CoursePlan plan)
        {
            detailCard.Title = plan.Semester.Name + " plan";
            detailBody.SuspendLayout();
            foreach (Control old in detailBody.Controls.Cast<Control>().ToList())
            {
                detailBody.Controls.Remove(old);
                old.Dispose();
            }

            AlertBox status;
            string decision;
            if (plan.Status == PlanStatus.Approved)
            {
                status = Alert(AlertKind.Success, "Approved by " + adviserName, "You can register these courses.");
                decision = "APPROVED";
            }
            else if (plan.Status == PlanStatus.Declined)
            {
                status = Alert(AlertKind.Error, "Declined by " + adviserName, "Please revise your plan and submit it again.");
                decision = "DECLINED";
            }
            else
            {
                status = Alert(AlertKind.Info, "Waiting for " + adviserName,
                    "Submitted " + plan.SubmittedAt.ToString("d MMM yyyy") + ". You'll see the decision here.");
                decision = "PENDING";
            }

            DataGridView courses = GridStyle.Create("Code", "Course", "Decision");
            courses.Dock = DockStyle.Top;
            courses.RowTemplate.Height = 44;
            GridStyle.UseMonoFont(courses, 0);
            GridStyle.UsePills(courses, 2);
            courses.Columns[0].FillWeight = 55;
            courses.Columns[1].FillWeight = 150;
            courses.Columns[2].FillWeight = 80;
            foreach (Course course in plan.Courses)
            {
                courses.Rows.Add(course.Code, course.Name, decision);
            }
            courses.Height = courses.ColumnHeadersHeight + Math.Max(1, plan.Courses.Count) * courses.RowTemplate.Height + 4;

            Label caption = new Label
            {
                Text = "ADVISER REMARKS",
                Dock = DockStyle.Top,
                Height = 30,
                Font = Theme.Mono(8f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.BottomLeft
            };
            RemarksBox remarks = new RemarksBox { Dock = DockStyle.Top, Text = plan.AdviserRemarks, Height = 84 };

            bool canRevise = plan.Status == PlanStatus.Declined && plan.Semester.StartDate.Date > DateTime.Today;
            if (canRevise)
            {
                Panel buttons = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Surface };
                BrutalButton revise = new BrutalButton
                {
                    Text = "REVISE PLAN",
                    Font = Theme.Mono(9f, FontStyle.Bold),
                    Bounds = new Rectangle(0, 14, 160, 48),
                    BackColor = Theme.Surface
                };
                revise.Click += (sender, e) =>
                {
                    if (revisePlan != null)
                    {
                        revisePlan();
                    }
                };
                buttons.Controls.Add(revise);
                detailBody.Controls.Add(buttons);
            }

            detailBody.Controls.Add(remarks);
            detailBody.Controls.Add(caption);
            detailBody.Controls.Add(Spacer(10));
            detailBody.Controls.Add(courses);
            detailBody.Controls.Add(Spacer(16));
            detailBody.Controls.Add(status);
            detailBody.ResumeLayout(true);
        }

        /// <summary>
        /// Returns the readable status of a plan.
        /// </summary>
        private static string StatusText(CoursePlan plan)
        {
            if (plan.Status == PlanStatus.Approved)
            {
                return "APPROVED";
            }
            if (plan.Status == PlanStatus.Declined)
            {
                return "DECLINED";
            }
            return "SUBMITTED";
        }
    }
}
