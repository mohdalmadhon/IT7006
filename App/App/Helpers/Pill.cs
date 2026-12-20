using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// Draws the small rounded status labels ("pills") used in grids and lists.
    /// </summary>
    public static class Pill
    {
        public static Color GreenSoft
        {
            get { return Theme.SuccessSoft; }
        }

        public static Color GraySoft
        {
            get { return Theme.GraySoft; }
        }

        public static Color PurpleSoft
        {
            get { return Theme.PurpleSoft; }
        }

        /// <summary>
        /// Returns the background colour for a status text.
        /// </summary>
        public static Color FillFor(string text)
        {
            switch ((text ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "COMPLETED":
                case "APPROVED":
                case "ELIGIBLE":
                case "ADVISER":
                    return GreenSoft;
                case "FAILED":
                case "DECLINED":
                case "BLOCKED":
                    return Theme.ErrorSoft;
                case "IN-PROGRESS":
                case "SUBMITTED":
                case "CORE":
                case "STUDENT":
                case "COREQUISITE":
                    return Theme.InfoSoft;
                case "PENDING":
                case "NOT SUBMITTED":
                case "PREREQUISITE":
                    return GraySoft;
                default:
                    return Theme.WarningSoft;
            }
        }

        /// <summary>
        /// Draws a pill with the colour for its text. Returns the area it used.
        /// </summary>
        public static Rectangle Draw(Graphics g, Rectangle area, string text, Font font)
        {
            return Draw(g, area, text, font, FillFor(text));
        }

        /// <summary>
        /// Draws a pill with the given colour. Returns the area it used.
        /// </summary>
        public static Rectangle Draw(Graphics g, Rectangle area, string text, Font font, Color fill)
        {
            text = (text ?? string.Empty).ToUpperInvariant();
            TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
            Size size = TextRenderer.MeasureText(g, text, font, Size.Empty, flags);
            int height = Math.Max(12, Math.Min(area.Height - 4, size.Height + 10));
            int width = Math.Min(Math.Max(12, area.Width), size.Width + 24);
            Rectangle pill = new Rectangle(area.X, area.Y + (area.Height - height) / 2, width, height);

            SmoothingMode previous = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Theme.RoundedRect(pill, height / 2))
            {
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(Theme.Main, Theme.BorderWidth))
                {
                    g.DrawPath(pen, path);
                }
            }
            g.SmoothingMode = previous;

            TextRenderer.DrawText(g, text, font, pill, Theme.Main,
                flags | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            return pill;
        }
    }
}
