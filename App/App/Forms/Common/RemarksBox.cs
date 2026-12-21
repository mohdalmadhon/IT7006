using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    // A read-only box showing an adviser's remarks
    public class RemarksBox : Control
    {
        private readonly Font font = Theme.Sans(10f);

        public RemarksBox()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
            Height = 84;
        }

        protected override void OnTextChanged(System.EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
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
            Rectangle box = new Rectangle(1, 1, Width - 3, Height - 3);
            using (SolidBrush brush = new SolidBrush(Theme.WarningSoft))
            {
                e.Graphics.FillRectangle(brush, box);
            }
            using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth) { DashStyle = DashStyle.Dash })
            {
                e.Graphics.DrawRectangle(pen, box);
            }
            string text = string.IsNullOrWhiteSpace(Text) ? "No remarks." : Text;
            Rectangle inner = new Rectangle(14, 10, Width - 28, Height - 20);
            TextRenderer.DrawText(e.Graphics, text, font, inner, Theme.Main,
                TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
        }
    }
}
