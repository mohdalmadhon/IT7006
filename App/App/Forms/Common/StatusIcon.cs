using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    // A round icon showing success, warning or error
    public class StatusIcon : Control
    {
        private readonly Font font = Theme.Heading(20f);
        private AlertKind kind = AlertKind.Error;

        public StatusIcon()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
            Size = new Size(72, 72);
        }

        public AlertKind Kind
        {
            get { return kind; }
            set { kind = value; Invalidate(); }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                font.Dispose();
            }
            base.Dispose(disposing);
        }

        // Draws the icon circle and symbol
        protected override void OnPaint(PaintEventArgs e)
        {
            Color fill = Theme.ErrorSoft;
            Color text = Theme.Main;
            string symbol = "!";
            if (kind == AlertKind.Success)
            {
                fill = Theme.Success;
                text = Color.White;
                symbol = "✓";
            }
            else if (kind == AlertKind.Info)
            {
                fill = Theme.InfoSoft;
                symbol = "?";
            }
            else if (kind == AlertKind.Warning)
            {
                fill = Theme.WarningSoft;
            }

            e.Graphics.Clear(BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int size = Width - 8;
            Rectangle shadow = new Rectangle(5, 5, size, size);
            Rectangle face = new Rectangle(1, 1, size, size);
            using (SolidBrush brush = new SolidBrush(Theme.Main))
            {
                e.Graphics.FillEllipse(brush, shadow);
            }
            using (SolidBrush brush = new SolidBrush(fill))
            {
                e.Graphics.FillEllipse(brush, face);
            }
            using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
            {
                e.Graphics.DrawEllipse(pen, face);
            }
            TextRenderer.DrawText(e.Graphics, symbol, font, face, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
