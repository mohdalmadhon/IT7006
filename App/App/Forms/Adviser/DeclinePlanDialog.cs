using System.Drawing;
using System.Windows.Forms;
using App.Forms.Common;
using App.Helpers;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Asks the adviser for remarks before declining a plan.
    /// </summary>
    public class DeclinePlanDialog : BrutalDialog
    {
        private readonly BrutalTextBox remarksBox = new BrutalTextBox { Multiline = true, MaxLength = 500 };
        private readonly Label errorLabel = new Label();

        /// <summary>
        /// Creates the dialog, prefilled with any remarks already typed.
        /// </summary>
        public DeclinePlanDialog(string remarks)
            : base("Decline plan", "DECLINE PLAN", 720)
        {
            PrimaryAction.FillColor = Theme.Danger;
            int left = 32;
            int width = ClientSize.Width - 64;

            AlertBox alert = new AlertBox
            {
                Kind = AlertKind.Warning,
                Title = "The student must revise and resubmit",
                Details = "Explain what should change so they can fix the plan.",
                Bounds = new Rectangle(left, 22, width, 74)
            };
            Label caption = new Label
            {
                Text = "REMARKS (REQUIRED)",
                Font = Theme.Mono(8f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface,
                Bounds = new Rectangle(left, 112, width, 20)
            };
            remarksBox.Text = remarks ?? string.Empty;
            remarksBox.Bounds = new Rectangle(left, 136, width, 110);
            remarksBox.TextChanged += (sender, e) =>
            {
                remarksBox.State = FieldState.Normal;
                errorLabel.Text = string.Empty;
            };
            errorLabel.Font = Theme.Mono(8f, FontStyle.Bold);
            errorLabel.ForeColor = Theme.Error;
            errorLabel.BackColor = Theme.Surface;
            errorLabel.Bounds = new Rectangle(left, 252, width, 22);

            Body.Controls.Add(alert);
            Body.Controls.Add(caption);
            Body.Controls.Add(remarksBox);
            Body.Controls.Add(errorLabel);
            BodyHeight = 284;
        }

        public string Remarks
        {
            get { return remarksBox.Text.Trim(); }
        }

        /// <summary>
        /// Checks that remarks were entered before the dialog closes.
        /// </summary>
        protected override bool Save()
        {
            if (InputValidator.IsEmpty(remarksBox.Text))
            {
                remarksBox.State = FieldState.Error;
                errorLabel.Text = "✕ Remarks are required when you decline a plan";
                remarksBox.Focus();
                return false;
            }
            return true;
        }
    }
}
