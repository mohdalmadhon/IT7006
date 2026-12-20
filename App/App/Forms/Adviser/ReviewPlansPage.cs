using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Rules;
using App.Services;
using AdviserModel = App.Models.Adviser;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Lists plans waiting for review and lets the adviser approve, modify or decline them.
    /// </summary>
    public class ReviewPlansPage : DashboardPage, IPageHeading
    {
        private readonly AdviserModel adviser;
        private readonly Action decided;
        private readonly EligibilityValidator validator = new EligibilityValidator();
        private List<CoursePlan> plans = new List<CoursePlan>();
        private ILookup<string, Enrollment> enrollments;
        private Dictionary<Guid, Course> courses = new Dictionary<Guid, Course>();
        private Dictionary<Guid, string> tracks = new Dictionary<Guid, string>();
        private int filter;

        /// <summary>
        /// Builds the page. decided is called after a decision so the menu badge can update.
        /// </summary>
        public ReviewPlansPage(AdviserModel adviser, Action decided)
        {
            this.adviser = adviser;
            this.decided = decided;
            LoadPlans();
            ShowList();
        }

        public string Heading { get; private set; }

        public string Subtitle { get; private set; }

        /// <summary>
        /// Loads the adviser's pending plans from the database.
        /// </summary>
        private void LoadPlans()
        {
            plans = new CoursePlanRepository().GetByAdviser(adviser.AdviserId);
            HashSet<string> ids = new HashSet<string>(plans.Select(p => p.Student.StudentId));
            enrollments = new EnrollmentRepository().GetAll().Where(e => ids.Contains(e.StudentId)).ToLookup(e => e.StudentId);
            courses = new CourseRepository().GetAll().ToDictionary(c => c.Id);
            tracks = new SpecializationRepository().GetAll().ToDictionary(s => s.Id, s => s.Name);
        }

        /// <summary>
        /// Returns the full course objects (with requisites) for the courses in a plan.
        /// </summary>
        private List<Course> FullCourses(CoursePlan plan)
        {
            return plan.Courses.Select(c =>
            {
                Course full;
                return courses.TryGetValue(c.Id, out full) ? full : c;
            }).ToList();
        }

        /// <summary>
        /// Runs the eligibility rules on every course in a plan.
        /// </summary>
        private List<EligibilityResult> Check(CoursePlan plan)
        {
            return validator.CheckPlan(FullCourses(plan), new EligibilityContext(enrollments[plan.Student.StudentId]));
        }

        /// <summary>
        /// Shows the list of pending plans.
        /// </summary>
        private void ShowList()
        {
            ClearRows();
            Heading = "Review Plans";
            Subtitle = "Plans submitted by your advisees";

            List<CoursePlan> pending = plans.Where(p => p.Status == null).OrderBy(p => p.SubmittedAt).ToList();
            List<CoursePlan> approved = plans.Where(p => p.Status == PlanStatus.Approved).ToList();
            List<CoursePlan> declined = plans.Where(p => p.Status == PlanStatus.Declined).ToList();

            ToggleGroup toggles = new ToggleGroup(new[]
            {
                "Pending (" + pending.Count + ")",
                "Approved (" + approved.Count + ")",
                "Declined (" + declined.Count + ")"
            });
            toggles.Select(filter);
            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(toggles, 0);
            AddToolbar(toolbar);

            DataGridView grid = GridStyle.Create("Student", "ID", "Semester", "Courses", "Submitted", "Checks");
            grid.RowTemplate.Height = 48;
            GridStyle.UseMonoFont(grid, 1);
            GridStyle.UsePills(grid, 5);
            grid.Columns[0].FillWeight = 120;
            grid.Columns[3].FillWeight = 60;
            GridStyle.AddAction(grid, "REVIEW", Theme.Accent, Color.White, 104, row =>
            {
                CoursePlan plan = GridStyle.TagOf<CoursePlan>(row);
                if (plan != null)
                {
                    BeginInvoke((Action)(() => ShowReview(plan)));
                }
            });
            GridStyle.ShowWhenEmpty(grid, () => filter == 0 ? "You're all caught up. No plans are waiting." : "No plans here yet");
            grid.CellDoubleClick += (sender, e) =>
            {
                CoursePlan plan = e.RowIndex >= 0 ? GridStyle.TagOf<CoursePlan>(grid.Rows[e.RowIndex]) : null;
                if (plan != null)
                {
                    BeginInvoke((Action)(() => ShowReview(plan)));
                }
            };
            AddFill(Card(null, grid));

            Action refill = () =>
            {
                grid.Rows.Clear();
                List<CoursePlan> rows = filter == 1 ? approved : filter == 2 ? declined : pending;
                foreach (CoursePlan plan in rows)
                {
                    string check = plan.Status == null
                        ? (Check(plan).All(r => r.IsEligible) ? "ELIGIBLE" : "WARNING")
                        : plan.Status == PlanStatus.Approved ? "APPROVED" : "DECLINED";
                    int index = grid.Rows.Add(plan.Student.GetFullName(), plan.Student.StudentId, plan.Semester.Name,
                        plan.Courses.Count, plan.SubmittedAt.ToString("d MMM yyyy"), check);
                    grid.Rows[index].Tag = plan;
                }
            };
            toggles.SelectionChanged += (sender, e) => { filter = toggles.SelectedIndex; refill(); };
            refill();
            RefreshHeading();
        }

        /// <summary>
        /// Shows one plan with its eligibility checks and the decision buttons.
        /// </summary>
        private void ShowReview(CoursePlan plan)
        {
            ClearRows();
            Heading = "Review Plan · " + plan.Student.GetFullName();
            Subtitle = plan.Semester.Name + " · submitted " + plan.SubmittedAt.ToString("d MMM yyyy");

            BrutalButton back = SecondaryButton("←  BACK TO PLANS");
            back.Click += (sender, e) => BeginInvoke((Action)ShowList);
            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(back, 0);
            AddToolbar(toolbar);

            List<EligibilityResult> results = Check(plan);
            List<Enrollment> history = enrollments[plan.Student.StudentId].ToList();
            AddColumns(62f, BuildRequestedCard(plan, results), BuildSummaryCard(plan, history));
            RefreshHeading();
        }

        /// <summary>
        /// Builds the card listing the requested courses and whether each passes the rules.
        /// </summary>
        private Control BuildRequestedCard(CoursePlan plan, List<EligibilityResult> results)
        {
            Panel body = new Panel { BackColor = Theme.Surface };

            DataGridView grid = GridStyle.Create("Code", "Course", "Prerequisites", "Check");
            grid.Dock = DockStyle.Top;
            grid.RowTemplate.Height = 44;
            GridStyle.UseMonoFont(grid, 0);
            GridStyle.UsePills(grid, 3);
            grid.Columns[0].FillWeight = 55;
            grid.Columns[1].FillWeight = 130;
            grid.Columns[2].FillWeight = 140;
            grid.Columns[3].FillWeight = 70;
            foreach (EligibilityResult result in results)
            {
                string requirements = string.Join(", ", result.Course.Requisites.Where(r => r.RequiredCourse != null).Select(r =>
                    (r.Type == RequisiteType.Corequisite ? "Coreq " : string.Empty) + r.RequiredCourse.Name
                    + (result.Checks.Any(c => c.Requisite == r && c.IsMet) ? " ✓" : " ✕")));
                string check = result.IsEligible ? "ELIGIBLE" : result.PrerequisitesMet ? "WARNING" : "BLOCKED";
                int index = grid.Rows.Add(result.Course.Code, result.Course.Name,
                    requirements.Length == 0 ? "—" : requirements, check);
                grid.Rows[index].Tag = result;
            }
            grid.Height = grid.ColumnHeadersHeight + Math.Max(1, results.Count) * grid.RowTemplate.Height + 4;

            if (plan.Status != null)
            {
                bool approved = plan.Status == PlanStatus.Approved;
                AlertBox decision = Alert(approved ? AlertKind.Success : AlertKind.Error,
                    approved ? "You approved this plan" : "You declined this plan",
                    "The student can see your decision under My Plans.");
                RemarksBox remarks = new RemarksBox { Dock = DockStyle.Top, Text = plan.AdviserRemarks };
                body.Controls.Add(remarks);
                body.Controls.Add(Caption("Remarks to student"));
                body.Controls.Add(Spacer(8));
                body.Controls.Add(grid);
                body.Controls.Add(Spacer(14));
                body.Controls.Add(decision);
                return Card("Requested courses", body);
            }

            BrutalTextBox remarksBox = new BrutalTextBox
            {
                Multiline = true,
                MaxLength = 500,
                Placeholder = "Write a note the student will see…",
                Dock = DockStyle.Top,
                Height = 96
            };

            Panel buttons = new Panel { Dock = DockStyle.Top, Height = 66, BackColor = Theme.Surface };
            BrutalButton approve = ActionButton("✓  APPROVE", Theme.Success, Color.White, 0);
            BrutalButton modify = ActionButton("✎  MODIFY", Theme.Surface, Theme.Main, 160);
            BrutalButton decline = ActionButton("✕  DECLINE", Theme.Danger, Color.White, 310);
            approve.Click += (sender, e) => BeginInvoke((Action)(() => Approve(plan, results, remarksBox.Text.Trim())));
            modify.Click += (sender, e) => BeginInvoke((Action)(() => Modify(plan)));
            decline.Click += (sender, e) => BeginInvoke((Action)(() => Decline(plan, remarksBox.Text.Trim())));
            buttons.Controls.Add(approve);
            buttons.Controls.Add(modify);
            buttons.Controls.Add(decline);

            body.Controls.Add(buttons);
            body.Controls.Add(remarksBox);
            body.Controls.Add(Caption("Remarks to student"));
            body.Controls.Add(Spacer(8));
            body.Controls.Add(grid);

            if (!results.All(r => r.IsEligible))
            {
                body.Controls.Add(Spacer(14));
                body.Controls.Add(Alert(AlertKind.Warning, "Some courses didn't pass the eligibility check",
                    "Look at the Check column before you approve, or modify the plan."));
            }
            return Card("Requested courses", body);
        }

        /// <summary>
        /// Builds the card summarising the student's record next to the plan.
        /// </summary>
        private Control BuildSummaryCard(CoursePlan plan, List<Enrollment> history)
        {
            List<Course> curriculum = StudentProgress.CurriculumFor(plan.Student.SpecializationId, courses.Values);
            StudentProgress progress = StudentProgress.Calculate(curriculum, history);
            string track;
            if (!tracks.TryGetValue(plan.Student.SpecializationId, out track))
            {
                track = "-";
            }

            Panel body = new Panel { BackColor = Theme.Surface };
            InfoList info = new InfoList { Dock = DockStyle.Top };
            info.AddRow("Track", track);
            info.AddRow("Completed", progress.CompletedCount + " / " + progress.CurriculumCount);
            info.AddRow("In progress", progress.InProgressCount + (progress.InProgressCount == 1 ? " course" : " courses"));
            info.AddRow("Failed", progress.Failed.Count == 0
                ? "None"
                : string.Join(", ", progress.Failed.Select(f => f.Course.Code + " " + f.Course.Name).Distinct()));

            Panel buttons = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Theme.Surface };
            BrutalButton historyButton = ActionButton("FULL HISTORY", Theme.Surface, Theme.Main, 0);
            historyButton.Click += (sender, e) =>
            {
                using (HistoryDialog dialog = new HistoryDialog(plan.Student.GetFullName(), history))
                {
                    dialog.ShowDialog(FindForm());
                }
            };
            buttons.Controls.Add(historyButton);

            body.Controls.Add(buttons);
            body.Controls.Add(info);
            return Card("Student summary", body);
        }

        /// <summary>
        /// Approves the plan with the given remarks, refusing if any course breaks a rule.
        /// </summary>
        private void Approve(CoursePlan plan, List<EligibilityResult> results, string remarks)
        {
            // r.IsEligible) => Warn the adviser in the confirmation if any course failed the eligibility check.
            string note = results.All(r => r.IsEligible)
                ? "The student will see your decision and remarks."
                : "Some courses didn't pass the eligibility check.";
            if (!ConfirmDialog.Ask(FindForm(), "Approve plan?",
                "Approve " + plan.Student.GetFullName() + "'s " + plan.Semester.Name + " plan with "
                + plan.Courses.Count + (plan.Courses.Count == 1 ? " course?" : " courses?"),
                note, "APPROVE", false))
            {
                return;
            }
            plan.Approve(string.IsNullOrEmpty(remarks) ? null : remarks);
            Save(plan, "Plan approved", plan.Student.FirstName + " can now register these courses.");
        }

        /// <summary>
        /// Declines the plan with the adviser's remarks.
        /// </summary>
        private void Decline(CoursePlan plan, string remarks)
        {
            using (DeclinePlanDialog dialog = new DeclinePlanDialog(remarks))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                {
                    return;
                }
                plan.Decline(dialog.Remarks);
            }
            Save(plan, "Plan declined", plan.Student.FirstName + " will see your remarks and can submit a revised plan.");
        }

        /// <summary>
        /// Opens the modify dialog so the adviser can change the plan before approving it.
        /// </summary>
        private void Modify(CoursePlan plan)
        {
            PlanningData data = null;
            if (!TryRun("Load offered courses", () => data = PlanningData.Load(plan.Student, plan.Semester,
                enrollments[plan.Student.StudentId].ToList())))
            {
                return;
            }

            using (ModifyPlanDialog dialog = new ModifyPlanDialog(plan, FullCourses(plan), data))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                {
                    return;
                }
                plan.Courses.Clear();
                foreach (Course course in dialog.SelectedCourses)
                {
                    plan.AddCourse(course);
                }
                plan.Approve(dialog.Reason);
            }
            Save(plan, "Plan changed and approved", plan.Student.FirstName + " will see the new courses and your reason.");
        }

        /// <summary>
        /// Saves the decision, shows a confirmation toast and returns to the list.
        /// </summary>
        private void Save(CoursePlan plan, string title, string message)
        {
            try
            {
                new CoursePlanRepository().Update(plan);
            }
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Review plan");
                MessageBox.Show(FindForm(), ex.Message, "SCAIS - Review plan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TryRun("Reload plans", LoadPlans);
                ShowList();
                return;
            }

            Toast(title, message);
            if (decided != null)
            {
                decided();
            }
            TryRun("Reload plans", LoadPlans);
            ShowList();
        }

        /// <summary>
        /// Creates a small caption label.
        /// </summary>
        private static Label Caption(string text)
        {
            return new Label
            {
                Text = text.ToUpperInvariant(),
                Dock = DockStyle.Top,
                Height = 30,
                Font = Theme.Mono(8f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.BottomLeft
            };
        }

        /// <summary>
        /// Creates a decision button with the given colours.
        /// </summary>
        private static BrutalButton ActionButton(string text, Color fill, Color textColor, int left)
        {
            return new BrutalButton
            {
                Text = text,
                FillColor = fill,
                TextColor = textColor,
                Font = Theme.Mono(9f, FontStyle.Bold),
                Bounds = new Rectangle(left, 14, 140, 48),
                BackColor = Theme.Surface
            };
        }
    }
}
