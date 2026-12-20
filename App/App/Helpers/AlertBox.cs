using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// Kind of alert: error, warning, information or success. Sets the alert colours and icon.
    /// </summary>
    public enum AlertKind
    {
        Error,
        Warning,
        Info,
        Success
    }

    /// <summary>
    /// A coloured message box with an icon, title and details.
    /// </summary>
    public class AlertBox : Control
    {
        private AlertKind kind = AlertKind.Error;
        private string title = string.Empty;
        private string message = string.Empty;
        private readonly Font titleFont = Theme.Mono(9f, FontStyle.Bold);
        private readonly Font messageFont = Theme.Sans(9.5f);
        private readonly Font iconFont = Theme.Mono(10f, FontStyle.Bold);

        /// <summary>
        /// Creates the alert box.
        /// </summary>
        public AlertBox()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
            Size = new Size(340, 66);
        }

        public AlertKind Kind
        {
            get { return kind; }
            set { kind = value; Invalidate(); }
        }

        public string Title
        {
            get { return title; }
            set { title = value ?? string.Empty; Invalidate(); }
        }

        public string Details
        {
            get { return message; }
            set { message = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>
        /// Releases the alert fonts.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                titleFont.Dispose();
                messageFont.Dispose();
                iconFont.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Draws the alert background, icon, title and details.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            Color soft = Theme.ErrorSoft;
            Color strong = Theme.Error;
            string symbol = "!";
            if (kind == AlertKind.Warning)
            {
                soft = Theme.WarningSoft;
                strong = Theme.Warning;
            }
            else if (kind == AlertKind.Info)
            {
                soft = Theme.InfoSoft;
                strong = Theme.Accent;
                symbol = "i";
            }
            else if (kind == AlertKind.Success)
            {
                soft = Theme.SuccessSoft;
                strong = Theme.Success;
                symbol = "✓";
            }

            Rectangle face = Theme.FaceRect(ClientSize, 0);
            Theme.DrawBox(g, face, 0, soft, Theme.Main, Theme.Main);

            int iconSize = 26;
            Rectangle icon = new Rectangle(face.X + 12, face.Y + (face.Height - iconSize) / 2, iconSize, iconSize);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush brush = new SolidBrush(strong))
            {
                g.FillEllipse(brush, icon);
            }
            using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
            {
                g.DrawEllipse(pen, icon);
            }
            TextRenderer.DrawText(g, symbol, iconFont, icon, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            int textLeft = icon.Right + 12;
            int textWidth = face.Right - textLeft - 10;
            Rectangle titleRect = new Rectangle(textLeft, face.Y + 9, textWidth, 18);
            Rectangle messageRect = new Rectangle(textLeft, titleRect.Bottom + 1, textWidth, face.Bottom - titleRect.Bottom - 6);
            TextRenderer.DrawText(g, title, titleFont, titleRect, Theme.Main,
                TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, message, messageFont, messageRect, Theme.Main,
                TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
        }
    }
}
