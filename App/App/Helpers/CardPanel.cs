using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// A card with a title, an optional count badge and an optional action button.
    /// </summary>
    public class CardPanel : BrutalPanel
    {
        private readonly Panel header = new Panel();
        private readonly Label titleLabel = new Label();
        private readonly CountBadge badge = new CountBadge();

        /// <summary>
        /// Creates the card.
        /// </summary>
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

        /// <summary>
        /// Adds a small button to the card header, such as "Review plans".
        /// </summary>
        public void SetAction(string text, System.Action onClick)
        {
            BrutalButton button = new BrutalButton
            {
                Text = text,
                FillColor = Theme.Surface,
                TextColor = Theme.Main,
                Font = Theme.Mono(8f, FontStyle.Bold),
                ShadowOffset = 3,
                BackColor = Theme.Surface,
                Dock = DockStyle.Right,
                Width = TextRenderer.MeasureText(text, Theme.Mono(8f, FontStyle.Bold)).Width + 34,
                Margin = new Padding(0)
            };
            button.Click += (sender, e) => onClick();
            Panel holder = new Panel { Dock = DockStyle.Right, Width = button.Width + 4, BackColor = Theme.Surface, Padding = new Padding(0, 4, 0, 4) };
            holder.Controls.Add(button);
            header.Controls.Add(holder);
            holder.BringToFront();
            titleLabel.BringToFront();
            header.Visible = true;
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

        /// <summary>
        /// The small count shown next to a card title.
        /// </summary>
        private class CountBadge : Control
        {
            private readonly Font font = Theme.Mono(8.5f, FontStyle.Bold);

            /// <summary>
            /// Creates the badge.
            /// </summary>
            public CountBadge()
            {
                SetStyle(ControlStyles.UserPaint
                    | ControlStyles.AllPaintingInWmPaint
                    | ControlStyles.OptimizedDoubleBuffer
                    | ControlStyles.ResizeRedraw, true);
                BackColor = Theme.Surface;
            }

            /// <summary>
            /// Resizes the badge to fit its text.
            /// </summary>
            protected override void OnTextChanged(System.EventArgs e)
            {
                Invalidate();
                base.OnTextChanged(e);
            }

            /// <summary>
            /// Releases the badge font.
            /// </summary>
            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    font.Dispose();
                }
                base.Dispose(disposing);
            }

            /// <summary>
            /// Draws the badge.
            /// </summary>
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
