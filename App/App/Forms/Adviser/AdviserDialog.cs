using System;
using System.Drawing;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Base layout for the adviser's plan dialogs: a title, a body for the dialog's own
    /// controls, and Cancel plus a main button. The main button closes the dialog with
    /// DialogResult.OK only when ValidateInput returns true.
    /// </summary>
    public abstract class AdviserDialog : Form
    {
        private readonly Panel body;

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

            body = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 14, 24, 8),
                BackColor = Theme.Surface
            };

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

            // Docked controls are laid out in reverse order of adding: fill first, then the edges.
            Controls.Add(body);
            Controls.Add(footer);
            Controls.Add(divider);
            Controls.Add(heading);

            CancelButton = cancel;
            ClientSize = new Size(width, 58 + 2 + bodyHeight + 22 + 74);
        }

        /// <summary>
        /// The area where the dialog adds its own controls.
        /// </summary>
        protected Panel Body
        {
            get { return body; }
        }

        /// <summary>
        /// Checks the dialog's input when the main button is clicked. Return false (after
        /// showing what is wrong) to keep the dialog open.
        /// </summary>
        protected abstract bool ValidateInput();
    }
}
