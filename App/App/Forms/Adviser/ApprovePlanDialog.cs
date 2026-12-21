using System;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Task 13: confirms approving a student's plan as submitted, with optional remarks
    /// for the student. Warns when some courses don't meet their requisites.
    /// </summary>
    public class ApprovePlanDialog : AdviserDialog
    {
        private readonly TextBox remarksBox = AdviserUi.RemarksBox();

        /// <param name="studentName">The student's full name.</param>
        /// <param name="semesterName">The semester the plan is for.</param>
        /// <param name="courseCount">How many courses the plan contains.</param>
        /// <param name="unmetCount">How many of those courses don't meet their requisites.</param>
        public ApprovePlanDialog(string studentName, string semesterName, int courseCount, int unmetCount)
            : base("Approve plan", "✓  APPROVE", Theme.Success, 620, unmetCount > 0 ? 46 + 10 + 66 + 28 + 96 : 46 + 28 + 96)
        {
            Label question = AdviserUi.Text(
                "Approve " + studentName + "'s plan for " + semesterName + " with "
                + courseCount + (courseCount == 1 ? " course?" : " courses?"), 46);

            // Docked controls are laid out in reverse order of adding: add from the bottom up.
            Body.Controls.Add(remarksBox);
            Body.Controls.Add(AdviserUi.Caption("Remarks to the student (optional)"));
            if (unmetCount > 0)
            {
                Body.Controls.Add(AdviserUi.Alert(AlertKind.Warning,
                    unmetCount + (unmetCount == 1 ? " course doesn't" : " courses don't") + " meet the requisites",
                    "Check the Requisites column before approving, or modify the plan instead."));
                Body.Controls.Add(AdviserUi.Spacer(10));
            }
            Body.Controls.Add(question);
        }

        /// <summary>
        /// The remarks the adviser wrote, or null if none.
        /// </summary>
        public string Remarks
        {
            get { return string.IsNullOrWhiteSpace(remarksBox.Text) ? null : remarksBox.Text.Trim(); }
        }

        protected override bool ValidateInput()
        {
            return true;
        }
    }
}
