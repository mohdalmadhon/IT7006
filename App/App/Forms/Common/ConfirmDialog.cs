using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    public class ConfirmDialog : BrutalDialog
    {
        public ConfirmDialog(string title, string message, string warning, string confirmText)
            : base(title, confirmText, 700)
        {
            PrimaryAction.FillColor = Theme.Danger;

            WarningIcon icon = new WarningIcon { Size = new Size(72, 72) };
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
            using (ConfirmDialog dialog = new ConfirmDialog(title, message, warning, confirmText))
            {
                return dialog.ShowDialog(owner) == DialogResult.OK;
            }
        }

        private class WarningIcon : Control
        {
            private readonly Font font = Theme.Heading(20f);

            public WarningIcon()
            {
                SetStyle(ControlStyles.UserPaint
                    | ControlStyles.AllPaintingInWmPaint
                    | ControlStyles.OptimizedDoubleBuffer
                    | ControlStyles.ResizeRedraw, true);
                BackColor = Theme.Surface;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    font.Dispose();
                }
                base.Dispose(disposing);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(BackColor);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int size = Width - 8;
                Rectangle shadow = new Rectangle(5, 5, size, size);
                Rectangle face = new Rectangle(1, 1, size, size);
                using (SolidBrush brush = new SolidBrush(Theme.Main))
                {
                    e.Graphics.FillEllipse(brush, shadow);
                }
                using (SolidBrush brush = new SolidBrush(Theme.ErrorSoft))
                {
                    e.Graphics.FillEllipse(brush, face);
                }
                using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
                {
                    e.Graphics.DrawEllipse(pen, face);
                }
                TextRenderer.DrawText(e.Graphics, "!", font, face, Theme.Main,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
