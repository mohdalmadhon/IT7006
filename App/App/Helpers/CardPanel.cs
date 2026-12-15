using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace App.Helpers
{
    public class CardPanel : BrutalPanel
    {
        private readonly Panel header = new Panel();
        private readonly Label titleLabel = new Label();
        private readonly CountBadge badge = new CountBadge();

        public CardPanel()
        {
            FillColor = Theme.Surface;
            ShadowOffset = 5;
            Padding = new Padding(18, 12, 18 + 5, 16 + 5);

            header.Dock = DockStyle.Top;
            header.Height = 44;
            header.BackColor = Theme.Surface;
            header.Visible = false;

            titleLabel.Dock = DockStyle.Fill;
            titleLabel.Font = Theme.Heading(13f);
            titleLabel.ForeColor = Theme.Main;
            titleLabel.BackColor = Theme.Surface;
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;

            badge.Dock = DockStyle.Right;
            badge.Width = 40;
            badge.Visible = false;

            header.Controls.Add(titleLabel);
            header.Controls.Add(badge);

            Body = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Surface
            };

            Controls.Add(Body);
            Controls.Add(header);
        }

        public Panel Body { get; }

        public string Title
        {
            get { return titleLabel.Text; }
            set
            {
                titleLabel.Text = value ?? string.Empty;
                header.Visible = !string.IsNullOrEmpty(titleLabel.Text);
            }
        }

        public string Badge
        {
            get { return badge.Text; }
            set
            {
                badge.Text = value ?? string.Empty;
                badge.Visible = !string.IsNullOrEmpty(badge.Text);
            }
        }

        private class CountBadge : Control
        {
            private readonly Font font = Theme.Mono(8.5f, FontStyle.Bold);

            public CountBadge()
            {
                SetStyle(ControlStyles.UserPaint
                    | ControlStyles.AllPaintingInWmPaint
                    | ControlStyles.OptimizedDoubleBuffer
                    | ControlStyles.ResizeRedraw, true);
                BackColor = Theme.Surface;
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
                int size = System.Math.Min(Width, Height) - 6;
                Rectangle circle = new Rectangle(Width - size - 2, (Height - size) / 2, size, size);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
                {
                    e.Graphics.DrawEllipse(pen, circle);
                }
                TextRenderer.DrawText(e.Graphics, Text, font, circle, Theme.Main,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }
    }
}
