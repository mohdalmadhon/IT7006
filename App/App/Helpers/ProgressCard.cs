using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// A card showing a large percentage and a progress bar.
    /// </summary>
    public class ProgressCard : BrutalPanel
    {
        private readonly Font labelFont = Theme.Mono(8f, FontStyle.Bold);
        private string caption = string.Empty;
        private string summary = string.Empty;
        private int percent;

        /// <summary>
        /// Creates the card.
        /// </summary>
        public ProgressCard()
        {
            FillColor = Theme.Surface;
            ShadowOffset = 5;
            Size = new Size(600, 96);
        }

        public string Caption
        {
            get { return caption; }
            set { caption = value ?? string.Empty; Invalidate(); }
        }

        public string Summary
        {
            get { return summary; }
            set { summary = value ?? string.Empty; Invalidate(); }
        }

        public int Percent
        {
            get { return percent; }
            set { percent = Math.Max(0, Math.Min(100, value)); Invalidate(); }
        }

        /// <summary>
        /// Releases the card fonts.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                labelFont.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Draws the percentage, caption and bar.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Rectangle face = Theme.FaceRect(ClientSize, ShadowOffset);
            int left = face.X + 22;
            int width = face.Width - 44;

            TextRenderer.DrawText(e.Graphics, caption.ToUpperInvariant(), labelFont,
                new Rectangle(left, face.Y + 16, width, 20), Theme.Sub, TextFormatFlags.Left | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(e.Graphics, summary.ToUpperInvariant(), labelFont,
                new Rectangle(left, face.Y + 16, width, 20), Theme.Sub, TextFormatFlags.Right | TextFormatFlags.SingleLine);

            Rectangle track = new Rectangle(left, face.Y + 48, width, 20);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Theme.RoundedRect(track, track.Height / 2))
            {
                using (SolidBrush brush = new SolidBrush(Theme.Surface))
                {
                    e.Graphics.FillPath(brush, path);
                }
                if (percent > 0)
                {
                    Region previous = e.Graphics.Clip;
                    e.Graphics.SetClip(path);
                    using (SolidBrush brush = new SolidBrush(Theme.Accent))
                    {
                        e.Graphics.FillRectangle(brush, track.X, track.Y, track.Width * percent / 100, track.Height);
                    }
                    using (Pen divider = new Pen(Theme.Main, Theme.BorderWidth))
                    {
                        int x = track.X + track.Width * percent / 100;
                        if (percent < 100)
                        {
                            e.Graphics.DrawLine(divider, x, track.Y, x, track.Bottom);
                        }
                    }
                    e.Graphics.Clip = previous;
                }
                using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }
    }
}
