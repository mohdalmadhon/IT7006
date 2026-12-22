using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Declines a plan. Remarks are required so the student knows what to change before resubmitting.
    /// </summary>
    public class DeclinePlanDialog : AdviserDialog
    {
        private readonly TextBox remarksBox = AdviserUi.RemarksBox();
        private readonly Label errorLabel = AdviserUi.ErrorLabel();

        public DeclinePlanDialog(string studentName, string semesterName)
            : base("Decline plan", "DECLINE", Theme.Danger, 620, 66 + 10 + 28 + 96 + 26)
        {
            remarksBox.TextChanged += (sender, e) => errorLabel.Text = string.Empty;

            Body.Controls.Add(errorLabel);
            Body.Controls.Add(remarksBox);
            Body.Controls.Add(AdviserUi.Caption("Remarks to the student (required)"));
            Body.Controls.Add(AdviserUi.Spacer(10));
            Body.Controls.Add(AdviserUi.Alert(AlertKind.Warning,
                "Decline " + studentName + "'s plan for " + semesterName,
                "Explain what the student should change. They will see your remarks with the decision."));
        }

        public string Remarks
        {
            get { return remarksBox.Text.Trim(); }
        }

        protected override bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(remarksBox.Text))
            {
                errorLabel.Text = "Remarks are required when you decline a plan.";
                remarksBox.Focus();
                return false;
            }
            return true;
        }
    }
}
