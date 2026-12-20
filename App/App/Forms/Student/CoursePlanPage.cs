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
using StudentModel = App.Models.Student;

namespace App.Forms.Student
{
    /// <summary>
    /// Lets a student choose offered courses for next semester and submit them to their adviser.
    /// </summary>
    public class CoursePlanPage : DashboardPage, IPageHeading
    {
        private readonly StudentModel student;
        private readonly Action openMyPlans;
        private readonly Semester semester;
        private readonly HashSet<Guid> selected = new HashSet<Guid>();
        private PlanningData data;
        private CoursePlan existing;
        private AdviserModel adviser;
        private DataGridView grid;
        private ChipList chips;
        private Label countLabel;
        private AlertBox errorBox;
        private bool locked;

        /// <summary>
        /// Builds the page. openMyPlans switches to the My Plans page after submitting.
        /// </summary>
        public CoursePlanPage(StudentModel student, Action openMyPlans)
        {
            this.student = student;
            this.openMyPlans = openMyPlans;
            semester = new SemesterRepository().GetNext();
            LoadPlan();
        }

        public string Heading
        {
            get { return semester == null ? "Course Plan" : "Course Plan · " + semester.Name; }
        }

        public string Subtitle
        {
            get { return "Pick your courses and send them to your adviser"; }
        }

        private string AdviserName
        {
            get { return adviser == null ? "your adviser" : adviser.GetFullName(); }
        }

        /// <summary>
        /// Loads the offered courses, the student's record and any plan already submitted.
        /// </summary>
        private void LoadPlan()
        {
            ClearRows();
            if (semester == null)
            {
                Panel empty = new Panel { BackColor = Theme.Surface };
                empty.Controls.Add(Alert(AlertKind.Info, "No upcoming semester yet",
                    "The administrator hasn't opened the next semester, so there's nothing to plan yet."));
                AddFill(Card(null, empty));
                return;
            }

            data = PlanningData.Load(student, semester);
            existing = new CoursePlanRepository().GetByStudent(student.StudentId)
                .FirstOrDefault(p => p.Semester != null && p.Semester.Id == semester.Id);
            adviser = string.IsNullOrEmpty(student.AdviserId)
                ? null
                : new UserRepository().GetAll().OfType<AdviserModel>().FirstOrDefault(a => a.AdviserId == student.AdviserId);
            locked = existing != null && existing.Status == PlanStatus.Approved;

            selected.Clear();
            if (existing != null)
            {
                foreach (Course course in existing.Courses)
                {
                    selected.Add(course.Id);
                }
            }

            AddColumns(60f, BuildOfferedCard(), BuildPlanCard());
            RefreshPlan();
        }

        /// <summary>
        /// Builds the card listing courses offered next semester with their eligibility.
        /// </summary>
        private Control BuildOfferedCard()
        {
            grid = GridStyle.Create(" ", "Code", "Course", "Corequisite", "Status");
            grid.RowTemplate.Height = 46;
            GridStyle.UseMonoFont(grid, 1);
            GridStyle.UsePills(grid, 4);
            grid.Columns[1].FillWeight = 60;
            grid.Columns[2].FillWeight = 150;
            grid.Columns[3].FillWeight = 90;
            grid.Columns[4].FillWeight = 70;
            GridStyle.UseCheckBoxes(grid, 0,
                row => Tagged(row) != null && selected.Contains(Tagged(row).Course.Id),
                row => !locked,
                row =>
                {
                    EligibilityResult result = Tagged(row);
                    if (result == null)
                    {
                        return;
                    }
                    if (!selected.Remove(result.Course.Id))
                    {
                        selected.Add(result.Course.Id);
                    }
                    RefreshPlan();
                });
            GridStyle.ShowWhenEmpty(grid, () => "No courses from your track are offered in " + semester.Name);

            foreach (EligibilityResult result in data.Results)
            {
                int index = grid.Rows.Add(
                    null,
                    result.Course.Code,
                    result.Course.Name,
                    PlanningData.CorequisiteText(result.Course),
                    result.IsEligible ? "ELIGIBLE" : "BLOCKED");
                grid.Rows[index].Tag = result;
            }
            return Card("Offered courses", grid);
        }

        /// <summary>
        /// Builds the card showing the courses chosen for the plan.
        /// </summary>
        private Control BuildPlanCard()
        {
            Panel body = new Panel { BackColor = Theme.Surface };

            chips = new ChipList { Dock = DockStyle.Top, Height = 56 };

            InfoList info = new InfoList { Dock = DockStyle.Top };
            countLabel = info.AddRow("Courses", "0");
            info.AddRow("Adviser", adviser == null ? "Not assigned yet" : adviser.GetFullName());
            info.AddRow("Semester", semester.Name);

            errorBox = Alert(AlertKind.Error, string.Empty, string.Empty);
            errorBox.Visible = false;

            Panel buttons = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.Surface };
            BrutalButton clearButton = new BrutalButton
            {
                Text = "CLEAR",
                FillColor = Theme.Surface,
                TextColor = Theme.Main,
                Font = Theme.Mono(9f, FontStyle.Bold),
                Bounds = new Rectangle(0, 4, 110, 48),
                BackColor = Theme.Surface,
                Enabled = !locked
            };
            BrutalButton submitButton = new BrutalButton
            {
                Text = existing == null ? "SUBMIT PLAN  →" : "SUBMIT AGAIN  →",
                Font = Theme.Mono(9f, FontStyle.Bold),
                Bounds = new Rectangle(124, 4, 190, 48),
                BackColor = Theme.Surface,
                Enabled = !locked && adviser != null
            };
            clearButton.Click += (sender, e) =>
            {
                selected.Clear();
                grid.Invalidate();
                RefreshPlan();
            };
            submitButton.Click += (sender, e) => BeginInvoke((Action)Submit);
            buttons.Controls.Add(clearButton);
            buttons.Controls.Add(submitButton);

            body.Controls.Add(errorBox);
            body.Controls.Add(Spacer(12));
            body.Controls.Add(buttons);
            body.Controls.Add(Spacer(14));
            body.Controls.Add(info);
            body.Controls.Add(Spacer(8));
            body.Controls.Add(chips);

            AlertBox status = StatusAlert();
            if (status != null)
            {
                status.Height = 84;
                body.Controls.Add(Spacer(16));
                body.Controls.Add(status);
            }
            return Card("Your plan", body);
        }

        /// <summary>
        /// Builds the message describing the state of the plan (draft, submitted, approved or declined).
        /// </summary>
        private AlertBox StatusAlert()
        {
            if (adviser == null)
            {
                return Alert(AlertKind.Warning, "You don't have an adviser yet",
                    "Ask the administrator to assign one before you submit a plan.");
            }
            if (existing == null)
            {
                return null;
            }
            if (existing.Status == PlanStatus.Approved)
            {
                return Alert(AlertKind.Success, "Approved by " + AdviserName,
                    string.IsNullOrEmpty(existing.AdviserRemarks) ? "You can register these courses." : existing.AdviserRemarks);
            }
            if (existing.Status == PlanStatus.Declined)
            {
                return Alert(AlertKind.Error, "Declined by " + AdviserName,
                    (string.IsNullOrEmpty(existing.AdviserRemarks) ? string.Empty : existing.AdviserRemarks + " ") + "Revise your plan and submit again.");
            }
            return Alert(AlertKind.Info, "Waiting for " + AdviserName,
                "Submitted " + existing.SubmittedAt.ToString("d MMM yyyy") + ". You can change it and submit again until it's reviewed.");
        }

        /// <summary>
        /// Updates the plan card after a course is added or removed.
        /// </summary>
        private void RefreshPlan()
        {
            List<Course> chosen = ChosenCourses();
            chips.SetChips(chosen.Select(c => c.Code));
            countLabel.Text = chosen.Count.ToString();
            errorBox.Visible = false;
        }

        /// <summary>
        /// Returns the courses currently ticked for the plan.
        /// </summary>
        private List<Course> ChosenCourses()
        {
            return data.Offered.Where(c => selected.Contains(c.Id)).OrderBy(c => c.Code).ToList();
        }

        /// <summary>
        /// Shows an error message above the plan.
        /// </summary>
        private void ShowError(string title, string details)
        {
            errorBox.Title = title;
            errorBox.Details = details;
            errorBox.Visible = true;
        }

        /// <summary>
        /// Checks the chosen courses and submits the plan for adviser review.
        /// </summary>
        private void Submit()
        {
            List<Course> chosen = ChosenCourses();
            if (chosen.Count == 0)
            {
                ShowError("Choose at least one course", "Tick the courses you want to take in " + semester.Name + ".");
                return;
            }

            // Check the whole plan at once so corequisites chosen together are accepted.
            List<EligibilityResult> results = data.CheckPlan(chosen);
            // !r.PrerequisitesMet).ToList(); => Missing prerequisites block the plan; the student can remove those courses in one step.
            List<EligibilityResult> blocked = results.Where(r => !r.PrerequisitesMet).ToList();
            if (blocked.Count > 0)
            {
                IEnumerable<KeyValuePair<string, string>> rows = blocked.Select(r => new KeyValuePair<string, string>(
                    r.Course.Code + " " + r.Course.Name, MissingText(r)));
                string count = blocked.Count == 1 ? "1 course is not eligible" : blocked.Count + " courses are not eligible";
                using (IssueDialog dialog = new IssueDialog("Plan can't be submitted", AlertKind.Error, count,
                    "Your plan was blocked by the prerequisite check.", "Course", "Missing requirement", rows,
                    "Remove the course from your plan, or ask your adviser for a recommendation.",
                    "KEEP EDITING", blocked.Count == 1 ? "REMOVE COURSE" : "REMOVE COURSES", true))
                {
                    if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        foreach (EligibilityResult result in blocked)
                        {
                            selected.Remove(result.Course.Id);
                        }
                        grid.Invalidate();
                        RefreshPlan();
                    }
                }
                return;
            }

            // !r.CorequisitesMet); => A missing corequisite only needs adding, so offer to add it instead of blocking.
            EligibilityResult needsCorequisite = results.FirstOrDefault(r => !r.CorequisitesMet);
            if (needsCorequisite != null)
            {
                HandleCorequisite(needsCorequisite);
                return;
            }

            string replaces = existing == null
                ? AdviserName + " will approve or decline it."
                : "This replaces the plan you submitted on " + existing.SubmittedAt.ToString("d MMM yyyy") + ".";
            if (!ConfirmDialog.Ask(FindForm(), "Submit plan?",
                "Send your " + semester.Name + " plan with " + chosen.Count + (chosen.Count == 1 ? " course" : " courses") + " to " + AdviserName + "?",
                replaces, "SUBMIT PLAN", false))
            {
                return;
            }

            try
            {
                new CoursePlanRepository().Submit(student, semester, chosen);
            }
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Submit course plan");
                ShowError("Couldn't submit your plan", ex.Message);
                return;
            }

            MessageDialog.Show(FindForm(), "Plan submitted",
                "Your " + semester.Name + " plan was sent to " + AdviserName + "." + Environment.NewLine
                + "You will see the decision and remarks under My Plans.",
                "GO TO MY PLANS", AlertKind.Success);
            if (openMyPlans != null)
            {
                openMyPlans();
            }
        }

        /// <summary>
        /// Offers to add a missing corequisite to the plan.
        /// </summary>
        private void HandleCorequisite(EligibilityResult result)
        {
            Course missing = result.Corequisites.First(c => !c.IsMet).RequiredCourse;
            EligibilityResult missingResult = data.ResultFor(missing.Id);
            bool canAdd = missingResult != null && missingResult.IsEligible;
            string note = canAdd
                ? null
                : missing.Code + " isn't available to you in " + semester.Name + ", so " + result.Course.Code + " can't be taken yet.";

            using (IssueDialog dialog = new IssueDialog("Corequisite needed", AlertKind.Warning,
                result.Course.Code + " " + result.Course.Name + " has a corequisite",
                missing.Code + " " + missing.Name + " must be taken in the same semester (or completed before).",
                null, null, null, note, "CANCEL",
                canAdd ? "ADD " + missing.Code + " TO PLAN" : "REMOVE " + result.Course.Code, !canAdd))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                {
                    return;
                }
            }

            if (canAdd)
            {
                selected.Add(missing.Id);
            }
            else
            {
                selected.Remove(result.Course.Id);
            }
            grid.Invalidate();
            RefreshPlan();
        }

        /// <summary>
        /// Returns the list of missing requisites as readable text.
        /// </summary>
        private string MissingText(EligibilityResult result)
        {
            if (result.BlockedReason != null)
            {
                return result.BlockedReason;
            }
            return string.Join("; ", result.Prerequisites.Where(c => !c.IsMet).Select(c =>
                "Prerequisite: " + c.RequiredCourse.Code + " " + c.RequiredCourse.Name
                + (data.Context.IsTaking(c.RequiredCourse.Id) ? " (in progress)" : " (not completed)")));
        }

        /// <summary>
        /// Returns the eligibility result stored in a grid row.
        /// </summary>
        private static EligibilityResult Tagged(DataGridViewRow row)
        {
            return GridStyle.TagOf<EligibilityResult>(row);
        }
    }
}
