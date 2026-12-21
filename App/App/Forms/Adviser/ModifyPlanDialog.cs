using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Helpers;
using App.Models;
using App.Services;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Task 13: lets the adviser change the courses in a student's plan and approve it with
    /// the change. A reason is required, the plan must keep at least one course, and the
    /// courses must actually change (otherwise Approve should be used).
    /// </summary>
    public class ModifyPlanDialog : AdviserDialog
    {
        private readonly CheckedListBox courseList = new CheckedListBox();
        private readonly TextBox reasonBox = AdviserUi.RemarksBox();
        private readonly Label errorLabel = new Label();
        private readonly HashSet<Guid> original;
        private readonly AdviserEligibility eligibility;

        /// <param name="studentName">The student's full name.</param>
        /// <param name="semesterName">The semester the plan is for.</param>
        /// <param name="choices">The courses the adviser can choose from (the plan's courses and the other offered courses).</param>
        /// <param name="currentCourseIds">The courses in the plan now; they start ticked.</param>
        /// <param name="eligibility">The requisite check for this student.</param>
        public ModifyPlanDialog(string studentName, string semesterName, IEnumerable<AdviserCourse> choices,
            IEnumerable<Guid> currentCourseIds, AdviserEligibility eligibility)
            : base("Modify plan", "SAVE AND APPROVE", Theme.Accent, 720, 46 + 26 + 230 + 26 + 28 + 96)
        {
            if (eligibility == null)
            {
                throw new ArgumentNullException(nameof(eligibility));
            }
            this.eligibility = eligibility;
            original = new HashSet<Guid>(currentCourseIds ?? Enumerable.Empty<Guid>());

            Label intro = AdviserUi.Text(studentName + " · " + semesterName + ". Tick the courses the plan should contain. "
                + "Saving approves the plan with these courses.", 46);

            courseList.Dock = DockStyle.Top;
            courseList.Height = 230;
            courseList.CheckOnClick = true;
            courseList.IntegralHeight = false;
            courseList.BorderStyle = BorderStyle.FixedSingle;
            courseList.Font = Theme.Sans(10f);
            courseList.ForeColor = Theme.Main;
            courseList.BackColor = Theme.Surface;
            foreach (AdviserCourse course in (choices ?? Enumerable.Empty<AdviserCourse>()).Where(c => c != null))
            {
                courseList.Items.Add(new ListItem(AdviserUi.CourseText(course), course), original.Contains(course.Id));
            }
            courseList.ItemCheck += (sender, e) => errorLabel.Text = string.Empty;

            errorLabel.Dock = DockStyle.Top;
            errorLabel.Height = 26;
            errorLabel.Font = Theme.Mono(8.5f, FontStyle.Bold);
            errorLabel.ForeColor = Theme.Error;
            errorLabel.BackColor = Theme.Surface;
            errorLabel.TextAlign = ContentAlignment.MiddleLeft;
            reasonBox.TextChanged += (sender, e) => errorLabel.Text = string.Empty;

            // Docked controls are laid out in reverse order of adding: add from the bottom up.
            Body.Controls.Add(errorLabel);
            Body.Controls.Add(reasonBox);
            Body.Controls.Add(AdviserUi.Caption("Reason for the change (required, shown to the student)"));
            Body.Controls.Add(courseList);
            Body.Controls.Add(AdviserUi.Caption("Courses"));
            Body.Controls.Add(intro);
        }

        /// <summary>
        /// The IDs of the ticked courses.
        /// </summary>
        public List<Guid> SelectedCourseIds
        {
            get
            {
                return courseList.CheckedItems.Cast<ListItem>()
                    .Select(item => ((AdviserCourse)item.Value).Id)
                    .ToList();
            }
        }

        /// <summary>
        /// The reason for the change, trimmed.
        /// </summary>
        public string Reason
        {
            get { return (reasonBox.Text ?? string.Empty).Trim(); }
        }

        protected override bool ValidateInput()
        {
            List<AdviserCourse> selected = courseList.CheckedItems.Cast<ListItem>()
                .Select(item => (AdviserCourse)item.Value)
                .ToList();
            if (selected.Count == 0)
            {
                errorLabel.Text = "✕ Keep at least one course. To reject the plan, use Decline instead.";
                return false;
            }
            if (new HashSet<Guid>(selected.Select(c => c.Id)).SetEquals(original))
            {
                errorLabel.Text = "✕ No courses were changed. To keep the plan as it is, use Approve instead.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(reasonBox.Text))
            {
                errorLabel.Text = "✕ Give a reason for the change.";
                reasonBox.Focus();
                return false;
            }

            // Warn (the brief says the system should block or warn) when a chosen course doesn't meet its requisites.
            HashSet<Guid> selection = new HashSet<Guid>(selected.Select(c => c.Id));
            List<AdviserCourseCheck> unmet = selected
                .Select(c => eligibility.Check(c, selection))
                .Where(check => !check.IsEligible)
                .ToList();
            if (unmet.Count > 0)
            {
                string list = string.Join("\n", unmet.Select(check => check.Course.Code + ": " + AdviserEligibility.Describe(check)));
                DialogResult answer = MessageBox.Show(this,
                    "These courses don't meet their requisites:\n\n" + list + "\n\nSave and approve the plan anyway?",
                    "SCAIS - Requisites not met",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
