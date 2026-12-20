using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace App.Helpers
{
    /// <summary>
    /// Colours, fonts and drawing helpers shared by every screen. Apply switches between light and dark themes.
    /// </summary>
    public static class Theme
    {
        private static readonly Dictionary<string, Color> AccentColors = new Dictionary<string, Color>
        {
            { "Blue", ColorTranslator.FromHtml("#2D8CF0") },
            { "Green", ColorTranslator.FromHtml("#27AE60") },
            { "Purple", ColorTranslator.FromHtml("#8E44AD") },
            { "Orange", ColorTranslator.FromHtml("#E67E22") },
            { "Pink", ColorTranslator.FromHtml("#E84393") }
        };

        static Theme()
        {
            Apply(AppearanceSettings.Default);
        }

        public static Color Background { get; private set; }
        public static Color Surface { get; private set; }
        public static Color Main { get; private set; }
        public static Color Sub { get; private set; }
        public static Color Line { get; private set; }
        public static Color Hover { get; private set; }
        public static Color Accent { get; private set; }
        public static Color Danger { get; private set; }
        public static Color Error { get; private set; }
        public static Color ErrorSoft { get; private set; }
        public static Color Success { get; private set; }
        public static Color SuccessSoft { get; private set; }
        public static Color Warning { get; private set; }
        public static Color WarningSoft { get; private set; }
        public static Color InfoSoft { get; private set; }
        public static Color GraySoft { get; private set; }
        public static Color Purple { get; private set; }
        public static Color PurpleSoft { get; private set; }
        public static float Scale { get; private set; }
        public static AppearanceSettings Current { get; private set; }

        public static IEnumerable<string> AccentNames
        {
            get { return AccentColors.Keys; }
        }

        /// <summary>
        /// Returns the colour for an accent name, or blue if the name is unknown.
        /// </summary>
        public static Color AccentColor(string name)
        {
            Color color;
            return name != null && AccentColors.TryGetValue(name, out color) ? color : AccentColors["Blue"];
        }

        /// <summary>
        /// Sets every theme colour and the text scale from the user's appearance settings.
        /// </summary>
        public static void Apply(AppearanceSettings settings)
        {
            settings = settings ?? AppearanceSettings.Default;
            Current = settings;
            bool dark = settings.Mode == ThemeMode.Dark;

            // Every screen reads its colours from these properties, so changing them here re-themes the whole app.
            Background = ColorTranslator.FromHtml(dark ? "#16171A" : "#F4F4F2");
            Surface = dark ? ColorTranslator.FromHtml("#212226") : Color.White;
            Main = ColorTranslator.FromHtml(dark ? "#E6E6E3" : "#323232");
            Sub = ColorTranslator.FromHtml(dark ? "#A3A3A0" : "#666666");
            Line = ColorTranslator.FromHtml(dark ? "#34363B" : "#DEDEDE");
            Hover = ColorTranslator.FromHtml(dark ? "#2A2C31" : "#F7F7F4");
            Accent = AccentColor(settings.AccentName);
            Danger = ColorTranslator.FromHtml("#D9534F");
            Error = ColorTranslator.FromHtml(dark ? "#FF6B5B" : "#E74C3C");
            ErrorSoft = ColorTranslator.FromHtml(dark ? "#4A2424" : "#FDECEA");
            Success = ColorTranslator.FromHtml("#2ECC71");
            SuccessSoft = ColorTranslator.FromHtml(dark ? "#1F3D2B" : "#DFF5E8");
            Warning = ColorTranslator.FromHtml("#F0AD4E");
            WarningSoft = ColorTranslator.FromHtml(dark ? "#4A3B1C" : "#FFF4E0");
            // The information colour is a soft version of the accent colour.
            InfoSoft = dark ? Blend(Accent, Surface, 0.72f) : Blend(Accent, Color.White, 0.88f);
            GraySoft = ColorTranslator.FromHtml(dark ? "#303136" : "#EFEFEC");
            Purple = ColorTranslator.FromHtml("#9B59B6");
            PurpleSoft = ColorTranslator.FromHtml(dark ? "#3B2A4D" : "#EADCF5");

            // Text size scales every font created through Mono, Sans and Heading.
            switch (settings.Size)
            {
                case TextSize.Small:
                    Scale = 0.92f;
                    break;
                case TextSize.Large:
                    Scale = 1.1f;
                    break;
                default:
                    Scale = 1f;
                    break;
            }
        }

        /// <summary>
        /// Returns the greyed-out version of a colour for disabled controls.
        /// </summary>
        public static Color Disabled(Color color)
        {
            return Blend(color, Surface, 0.5f);
        }

        public const int BorderWidth = 2;
        public const int Radius = 6;

        private static readonly string MonoFamily = PickFamily("JetBrains Mono", "Cascadia Mono", "Consolas");
        private static readonly string SansFamily = PickFamily("Hedvig Letters Sans", "Segoe UI");
        private static readonly string HeadingFamily = PickFamily("Liter", "Segoe UI Semibold", "Segoe UI");

        /// <summary>
        /// Returns the monospace font at the given size, scaled by the text size setting.
        /// </summary>
        public static Font Mono(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font(MonoFamily, size * Scale, style);
        }

        /// <summary>
        /// Returns the sans-serif font at the given size, scaled by the text size setting.
        /// </summary>
        public static Font Sans(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font(SansFamily, size * Scale, style);
        }

        /// <summary>
        /// Returns the bold heading font at the given size, scaled by the text size setting.
        /// </summary>
        public static Font Heading(float size)
        {
            return new Font(HeadingFamily, size * Scale, FontStyle.Bold);
        }

        /// <summary>
        /// Mixes two colours. amount 0 gives from and 1 gives to.
        /// </summary>
        public static Color Blend(Color from, Color to, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }

        /// <summary>
        /// Returns a rounded rectangle path.
        /// </summary>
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

        /// <summary>
        /// Returns the area of a box without its shadow.
        /// </summary>
        public static Rectangle FaceRect(Size size, int shadowOffset)
        {
            int inset = BorderWidth / 2;
            return new Rectangle(inset, inset,
                Math.Max(1, size.Width - shadowOffset - BorderWidth),
                Math.Max(1, size.Height - shadowOffset - BorderWidth));
        }

        /// <summary>
        /// Draws a box with a hard shadow and border.
        /// </summary>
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

        /// <summary>
        /// Returns the first installed font family from the list.
        /// </summary>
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
