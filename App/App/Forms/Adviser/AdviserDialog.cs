using System.Drawing;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Shared layout for the approve, modify and decline dialogs: a heading, a body for the
    /// dialog's own controls, and Cancel plus the main button. The main button only closes
    /// the dialog with OK when ValidateInput returns true.
    /// </summary>
    public abstract class AdviserDialog : Form
    {
        protected AdviserDialog(string title, string primaryText, Color primaryColor, int width, int bodyHeight)
        {
            Text = "SCAIS - " + title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.Surface;
            Font = Theme.Sans(9.75f);

            Label heading = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 58,
                Padding = new Padding(24, 16, 24, 0),
                Font = Theme.Heading(16f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface
            };
            Panel divider = new Panel { Dock = DockStyle.Top, Height = 2, BackColor = Theme.Main };
            Body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 14, 24, 8), BackColor = Theme.Surface };

            BrutalButton cancel = AdviserUi.SecondaryButton("CANCEL", 130);
            cancel.DialogResult = DialogResult.Cancel;
            BrutalButton primary = new BrutalButton
            {
                Text = primaryText,
                Width = 190,
                Height = 48,
                FillColor = primaryColor,
                TextColor = Color.White
            };
            primary.Click += (sender, e) =>
            {
                if (ValidateInput())
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };
            FlowLayoutPanel footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 74,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(20, 12, 20, 12),
                BackColor = Theme.Surface,
                WrapContents = false
            };
            footer.Controls.Add(primary);
            footer.Controls.Add(cancel);

            Controls.Add(Body);
            Controls.Add(footer);
            Controls.Add(divider);
            Controls.Add(heading);

            CancelButton = cancel;
            // heading + divider + body + body padding + footer
            ClientSize = new Size(width, 58 + 2 + bodyHeight + 22 + 74);
        }

        protected Panel Body { get; private set; }

        /// <summary>
        /// Called when the main button is clicked. Return false, after showing the problem, to keep the dialog open.
        /// </summary>
        protected abstract bool ValidateInput();
    }
}
