using System.Drawing;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    // Asks the user to confirm an action, with an optional warning
    public class ConfirmDialog : BrutalDialog
    {
        public ConfirmDialog(string title, string message, string warning, string confirmText)
            : this(title, message, warning, confirmText, true)
        {
        }

        public ConfirmDialog(string title, string message, string warning, string confirmText, bool danger)
            : base(title, confirmText, 700)
        {
            PrimaryAction.FillColor = danger ? Theme.Danger : Theme.Accent;

            StatusIcon icon = new StatusIcon { Kind = danger ? AlertKind.Error : AlertKind.Info };
            Label messageLabel = new Label
            {
                Text = message ?? string.Empty,
                Font = Theme.Sans(11f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.TopCenter
            };
            Label warningLabel = new Label
            {
                Text = warning ?? string.Empty,
                Font = Theme.Sans(11f, FontStyle.Bold),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.TopCenter
            };

            int width = ClientSize.Width;
            icon.Location = new Point((width - icon.Width) / 2, 26);
            messageLabel.Bounds = new Rectangle(40, 112, width - 80, 56);
            warningLabel.Bounds = new Rectangle(40, 170, width - 80, 28);
            Body.Controls.Add(icon);
            Body.Controls.Add(messageLabel);
            Body.Controls.Add(warningLabel);
            BodyHeight = 218;
        }

        public static bool Ask(IWin32Window owner, string title, string message, string warning, string confirmText)
        {
            return Ask(owner, title, message, warning, confirmText, true);
        }

        public static bool Ask(IWin32Window owner, string title, string message, string warning, string confirmText, bool danger)
        {
            using (ConfirmDialog dialog = new ConfirmDialog(title, message, warning, confirmText, danger))
            {
                return dialog.ShowDialog(owner) == DialogResult.OK;
            }
        }
    }
}
