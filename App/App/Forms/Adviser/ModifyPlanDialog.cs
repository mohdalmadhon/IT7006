using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.Helpers;
using App.Models;
using App.Services;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Lets the adviser change the courses in a plan and approve it with the change.
    /// A reason is required, at least one course must stay, and the courses must actually change.
    /// </summary>
    public class ModifyPlanDialog : AdviserDialog
    {
        private readonly CheckedListBox courseList = new CheckedListBox();
        private readonly TextBox reasonBox = AdviserUi.RemarksBox();
        private readonly Label errorLabel = AdviserUi.ErrorLabel();
        private readonly HashSet<Guid> original;
        private readonly AdviserEligibility eligibility;

        /// <summary>
        /// choices are the courses the adviser can pick from (the plan's courses and the other
        /// offered courses); the ones in currentCourseIds start ticked.
        /// </summary>
        public ModifyPlanDialog(string studentName, string semesterName, List<AdviserCourse> choices,
            IEnumerable<Guid> currentCourseIds, AdviserEligibility eligibility)
            : base("Modify plan", "SAVE AND APPROVE", Theme.Accent, 720, 46 + 26 + 230 + 26 + 28 + 96)
        {
            this.eligibility = eligibility;
            original = new HashSet<Guid>(currentCourseIds);

            courseList.Dock = DockStyle.Top;
            courseList.Height = 230;
            courseList.CheckOnClick = true;
            courseList.IntegralHeight = false;
            courseList.BorderStyle = BorderStyle.FixedSingle;
            courseList.Font = Theme.Sans(10f);
            courseList.ForeColor = Theme.Main;
            courseList.BackColor = Theme.Surface;
            foreach (AdviserCourse course in choices)
            {
                courseList.Items.Add(new ListItem(AdviserUi.CourseText(course), course), original.Contains(course.Id));
            }
            courseList.ItemCheck += (sender, e) => errorLabel.Text = string.Empty;
            reasonBox.TextChanged += (sender, e) => errorLabel.Text = string.Empty;

            Body.Controls.Add(errorLabel);
            Body.Controls.Add(reasonBox);
            Body.Controls.Add(AdviserUi.Caption("Reason for the change (required, shown to the student)"));
            Body.Controls.Add(courseList);
            Body.Controls.Add(AdviserUi.Caption("Courses"));
            Body.Controls.Add(AdviserUi.Text(studentName + " · " + semesterName
                + ". Tick the courses the plan should contain. Saving approves the plan with these courses.", 46));
        }

        public List<Guid> SelectedCourseIds
        {
            get { return SelectedCourses().Select(c => c.Id).ToList(); }
        }

        public string Reason
        {
            get { return reasonBox.Text.Trim(); }
        }

        protected override bool ValidateInput()
        {
            List<AdviserCourse> selected = SelectedCourses();
            if (selected.Count == 0)
            {
                errorLabel.Text = "Keep at least one course. To reject the plan, use Decline instead.";
                return false;
            }
            if (original.SetEquals(selected.Select(c => c.Id)))
            {
                errorLabel.Text = "No courses were changed. To keep the plan as it is, use Approve instead.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(reasonBox.Text))
            {
                errorLabel.Text = "Give a reason for the change.";
                reasonBox.Focus();
                return false;
            }

            // the brief says the system should block or warn; the adviser decides here
            List<AdviserCourseCheck> unmet = eligibility.CheckTogether(selected).Where(c => !c.IsEligible).ToList();
            if (unmet.Count > 0)
            {
                string list = string.Join("\n", unmet.Select(c => c.Course.Code + ": " + AdviserEligibility.Describe(c)));
                DialogResult answer = MessageBox.Show(this,
                    "These courses don't meet their requisites:\n\n" + list + "\n\nSave and approve the plan anyway?",
                    "SCAIS - Requisites not met",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                return answer == DialogResult.Yes;
            }
            return true;
        }

        private List<AdviserCourse> SelectedCourses()
        {
            return courseList.CheckedItems.Cast<ListItem>().Select(item => (AdviserCourse)item.Value).ToList();
        }
    }
}
