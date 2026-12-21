using System;
using System.Drawing;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Task 13: declines a student's plan. Remarks are required so the student knows
    /// what to change before submitting again.
    /// </summary>
    public class DeclinePlanDialog : AdviserDialog
    {
        private readonly TextBox remarksBox = AdviserUi.RemarksBox();
        private readonly Label errorLabel = new Label();

        /// <param name="studentName">The student's full name.</param>
        /// <param name="semesterName">The semester the plan is for.</param>
        public DeclinePlanDialog(string studentName, string semesterName)
            : base("Decline plan", "✕  DECLINE", Theme.Danger, 620, 66 + 10 + 28 + 96 + 26)
        {
            AlertBox alert = AdviserUi.Alert(AlertKind.Warning,
                "Decline " + studentName + "'s plan for " + semesterName,
                "Explain what the student should change. They will see your remarks with the decision.");

            errorLabel.Dock = DockStyle.Top;
            errorLabel.Height = 26;
            errorLabel.Font = Theme.Mono(8.5f, FontStyle.Bold);
            errorLabel.ForeColor = Theme.Error;
            errorLabel.BackColor = Theme.Surface;
            errorLabel.TextAlign = ContentAlignment.MiddleLeft;
            remarksBox.TextChanged += (sender, e) => errorLabel.Text = string.Empty;

            // Docked controls are laid out in reverse order of adding: add from the bottom up.
            Body.Controls.Add(errorLabel);
            Body.Controls.Add(remarksBox);
            Body.Controls.Add(AdviserUi.Caption("Remarks to the student (required)"));
            Body.Controls.Add(AdviserUi.Spacer(10));
            Body.Controls.Add(alert);
        }

        /// <summary>
        /// The adviser's remarks, trimmed.
        /// </summary>
        public string Remarks
        {
            get { return (remarksBox.Text ?? string.Empty).Trim(); }
        }

        protected override bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(remarksBox.Text))
            {
                errorLabel.Text = "✕ Remarks are required when you decline a plan.";
                remarksBox.Focus();
                return false;
            }
            return true;
        }
    }
}
