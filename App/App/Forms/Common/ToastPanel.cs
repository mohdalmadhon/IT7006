using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    /// <summary>
    /// A small message that appears in the corner of the window after an action, such as "Changes saved".
    /// </summary>
    public class ToastPanel : Control
    {
        private const int Shadow = 5;

        private readonly Font titleFont = Theme.Mono(9f, FontStyle.Bold);
        private readonly Font detailsFont = Theme.Sans(9.5f);
        private readonly Font iconFont = Theme.Mono(10f, FontStyle.Bold);
        private readonly string title;
        private readonly string details;
        private readonly AlertKind kind;

        /// <summary>
        /// Creates a toast with a title, details and kind.
        /// </summary>
        public ToastPanel(string title, string details, AlertKind kind)
        {
            this.title = title ?? string.Empty;
            this.details = details ?? string.Empty;
            this.kind = kind;
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw
                | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Theme.Background;
            Size = new Size(400, string.IsNullOrEmpty(this.details) ? 62 : 84);
            Cursor = Cursors.Hand;
        }

        /// <summary>
        /// Releases the toast fonts.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                titleFont.Dispose();
                detailsFont.Dispose();
                iconFont.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Draws the toast box, shadow, icon and text.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            Color soft = Theme.SuccessSoft;
            Color strong = Theme.Success;
            string symbol = "✓";
            if (kind == AlertKind.Error)
            {
                soft = Theme.ErrorSoft;
                strong = Theme.Error;
                symbol = "!";
            }
            else if (kind == AlertKind.Warning)
            {
                soft = Theme.WarningSoft;
                strong = Theme.Warning;
                symbol = "!";
            }
            else if (kind == AlertKind.Info)
            {
                soft = Theme.InfoSoft;
                strong = Theme.Accent;
                symbol = "i";
            }

            Rectangle face = Theme.FaceRect(ClientSize, Shadow);
            Theme.DrawBox(g, face, Shadow, soft, Theme.Main, Theme.Main);

            Rectangle icon = new Rectangle(face.X + 14, face.Y + (face.Height - 26) / 2, 26, 26);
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

            int left = icon.Right + 12;
            int width = face.Right - left - 12;
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            if (details.Length == 0)
            {
                TextRenderer.DrawText(g, title, titleFont, new Rectangle(left, face.Y, width, face.Height), Theme.Main,
                    flags | TextFormatFlags.VerticalCenter);
                return;
            }
            TextRenderer.DrawText(g, title, titleFont, new Rectangle(left, face.Y + 12, width, 20), Theme.Main, flags);
            TextRenderer.DrawText(g, details, detailsFont, new Rectangle(left, face.Y + 34, width, face.Height - 40), Theme.Main,
                TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
        }
    }
}
