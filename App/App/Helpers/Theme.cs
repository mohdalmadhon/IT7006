using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace App.Helpers
{
    public static class Theme
    {
        public static readonly Color Background = ColorTranslator.FromHtml("#F4F4F2");
        public static readonly Color Surface = Color.White;
        public static readonly Color Main = ColorTranslator.FromHtml("#323232");
        public static readonly Color Sub = ColorTranslator.FromHtml("#666666");
        public static readonly Color Accent = ColorTranslator.FromHtml("#2D8CF0");
        public static readonly Color Danger = ColorTranslator.FromHtml("#D9534F");
        public static readonly Color Error = ColorTranslator.FromHtml("#E74C3C");
        public static readonly Color ErrorSoft = ColorTranslator.FromHtml("#FDECEA");
        public static readonly Color Success = ColorTranslator.FromHtml("#2ECC71");
        public static readonly Color SuccessSoft = ColorTranslator.FromHtml("#DFF5E8");
        public static readonly Color Warning = ColorTranslator.FromHtml("#F0AD4E");
        public static readonly Color WarningSoft = ColorTranslator.FromHtml("#FFF4E0");
        public static readonly Color InfoSoft = ColorTranslator.FromHtml("#E7F2FE");

        public const int BorderWidth = 2;
        public const int Radius = 6;

        private static readonly string MonoFamily = PickFamily("JetBrains Mono", "Cascadia Mono", "Consolas");
        private static readonly string SansFamily = PickFamily("Hedvig Letters Sans", "Segoe UI");
        private static readonly string HeadingFamily = PickFamily("Liter", "Segoe UI Semibold", "Segoe UI");

        public static Font Mono(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font(MonoFamily, size, style);
        }

        public static Font Sans(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font(SansFamily, size, style);
        }

        public static Font Heading(float size)
        {
            return new Font(HeadingFamily, size, FontStyle.Bold);
        }

        public static Color Blend(Color from, Color to, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }
            int diameter = radius * 2;
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Rectangle FaceRect(Size size, int shadowOffset)
        {
            int inset = BorderWidth / 2;
            return new Rectangle(inset, inset,
                Math.Max(1, size.Width - shadowOffset - BorderWidth),
                Math.Max(1, size.Height - shadowOffset - BorderWidth));
        }

        public static void DrawBox(Graphics g, Rectangle face, int shadowOffset, Color fill, Color border, Color shadow)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (shadowOffset > 0)
            {
                Rectangle shadowRect = face;
                shadowRect.Offset(shadowOffset, shadowOffset);
                using (GraphicsPath path = RoundedRect(shadowRect, Radius))
                using (SolidBrush brush = new SolidBrush(shadow))
                {
                    g.FillPath(brush, path);
                }
            }
            using (GraphicsPath path = RoundedRect(face, Radius))
            {
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(border, BorderWidth))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        private static string PickFamily(params string[] names)
        {
            HashSet<string> installed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (InstalledFontCollection fonts = new InstalledFontCollection())
            {
                foreach (FontFamily family in fonts.Families)
                {
                    installed.Add(family.Name);
                }
            }
            foreach (string name in names)
            {
                if (installed.Contains(name))
                {
                    return name;
                }
            }
            return names[names.Length - 1];
        }
    }
}
