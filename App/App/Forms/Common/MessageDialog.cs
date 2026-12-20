using System.Drawing;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    /// <summary>
    /// Shows a message with a single button.
    /// </summary>
    public class MessageDialog : BrutalDialog
    {
        /// <summary>
        /// Creates the message dialog.
        /// </summary>
        public MessageDialog(string title, string message, string buttonText, AlertKind kind)
            : base(title, buttonText, 660)
        {
            SecondaryAction.Visible = false;
            CancelButton = null;

            StatusIcon icon = new StatusIcon { Kind = kind };
            Label messageLabel = new Label
            {
                Text = message ?? string.Empty,
                Font = Theme.Sans(11f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.TopCenter
            };

            int width = ClientSize.Width;
            icon.Location = new Point((width - icon.Width) / 2, 26);
            messageLabel.Bounds = new Rectangle(40, 114, width - 80, 64);
            Body.Controls.Add(icon);
            Body.Controls.Add(messageLabel);
            BodyHeight = 196;
        }

        /// <summary>
        /// Shows a message dialog and waits for the user to close it.
        /// </summary>
        public static void Show(IWin32Window owner, string title, string message, string buttonText, AlertKind kind)
        {
            using (MessageDialog dialog = new MessageDialog(title, message, buttonText, kind))
            {
                dialog.ShowDialog(owner);
            }
        }
    }
}
