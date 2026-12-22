using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Confirms approving a plan as submitted, with optional remarks for the student.
    /// Shows a warning when some courses don't meet their requisites.
    /// </summary>
    public class ApprovePlanDialog : AdviserDialog
    {
        private readonly TextBox remarksBox = AdviserUi.RemarksBox();

        public ApprovePlanDialog(string studentName, string semesterName, int courseCount, int unmetCount)
            : base("Approve plan", "APPROVE", Theme.Success, 620, unmetCount > 0 ? 46 + 10 + 66 + 28 + 96 : 46 + 28 + 96)
        {
            Body.Controls.Add(remarksBox);
            Body.Controls.Add(AdviserUi.Caption("Remarks to the student (optional)"));
            if (unmetCount > 0)
            {
                Body.Controls.Add(AdviserUi.Alert(AlertKind.Warning,
                    unmetCount + (unmetCount == 1 ? " course doesn't" : " courses don't") + " meet the requisites",
                    "Check the Requisites column before approving, or modify the plan instead."));
                Body.Controls.Add(AdviserUi.Spacer(10));
            }
            Body.Controls.Add(AdviserUi.Text("Approve " + studentName + "'s plan for " + semesterName + " with "
                + courseCount + (courseCount == 1 ? " course?" : " courses?"), 46));
        }

        // null when the adviser left the box empty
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
