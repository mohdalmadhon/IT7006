using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// Horizontal progress bars for each requirement group, such as core and track courses.
    /// </summary>
    public class RequirementBars : Control
    {
        private const int RowHeight = 44;

        private readonly List<Bar> bars = new List<Bar>();
        private readonly Font labelFont = Theme.Mono(9f, FontStyle.Bold);

        /// <summary>
        /// Creates the control.
        /// </summary>
        public RequirementBars()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
        }

        /// <summary>
        /// Adds a bar showing done out of total.
        /// </summary>
        public void AddBar(string label, int done, int total, Color fill)
        {
            bars.Add(new Bar { Label = label ?? string.Empty, Done = done, Total = total, Fill = fill });
            Height = bars.Count * RowHeight;
            Invalidate();
        }

        /// <summary>
        /// Releases the fonts.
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
        /// Draws every bar with its label and count.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            int labelWidth = Math.Min(220, Width / 3);
            int countWidth = 90;
            int barWidth = Math.Max(40, Width - labelWidth - countWidth - 20);
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;

            for (int i = 0; i < bars.Count; i++)
            {
                Bar bar = bars[i];
                int y = i * RowHeight;
                TextRenderer.DrawText(g, bar.Label, labelFont, new Rectangle(0, y, labelWidth, RowHeight), Theme.Main, flags);

                Rectangle track = new Rectangle(labelWidth, y + (RowHeight - 20) / 2, barWidth, 20);
                int percent = bar.Total <= 0 ? 0 : Math.Min(100, bar.Done * 100 / bar.Total);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = Theme.RoundedRect(track, track.Height / 2))
                {
                    using (SolidBrush brush = new SolidBrush(Theme.Surface))
                    {
                        g.FillPath(brush, path);
                    }
                    if (percent > 0)
                    {
                        Region previous = g.Clip;
                        g.SetClip(path);
                        using (SolidBrush brush = new SolidBrush(bar.Fill))
                        {
                            g.FillRectangle(brush, track.X, track.Y, track.Width * percent / 100, track.Height);
                        }
                        if (percent < 100)
                        {
                            using (Pen divider = new Pen(Theme.Main, Theme.BorderWidth))
                            {
                                int x = track.X + track.Width * percent / 100;
                                g.DrawLine(divider, x, track.Y, x, track.Bottom);
                            }
                        }
                        g.Clip = previous;
                    }
                    using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
                    {
                        g.DrawPath(pen, path);
                    }
                }

                TextRenderer.DrawText(g, bar.Done + " / " + bar.Total, labelFont,
                    new Rectangle(track.Right + 18, y, countWidth, RowHeight), Theme.Main, flags);
            }
        }

        /// <summary>
        /// One requirement bar.
        /// </summary>
        private class Bar
        {
            public string Label { get; set; }
            public int Done { get; set; }
            public int Total { get; set; }
            public Color Fill { get; set; }
        }
    }
}
