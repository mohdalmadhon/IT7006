using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Models;
using App.Services;

namespace App.Helpers
{
    /// <summary>
    /// Draws a specialization's courses in year columns with arrows for prerequisites.
    /// </summary>
    public class CurriculumFlowchart : Control
    {
        private const int BoxWidth = 230;
        private const int BoxHeight = 64;
        private const int ColumnGap = 64;
        private const int RowGap = 18;
        private const int HeaderHeight = 34;
        private const int LegendHeight = 56;

        private readonly Font headerFont = Theme.Mono(8f, FontStyle.Bold);
        private readonly Font codeFont = Theme.Mono(8.5f, FontStyle.Bold);
        private readonly Font nameFont = Theme.Sans(10f);
        private readonly Font arrowFont = Theme.Sans(14f);
        private readonly Font pillFont = Theme.Mono(7.5f, FontStyle.Bold);
        private readonly Font noteFont = Theme.Mono(8f);
        private List<Course>[] columns = EmptyColumns();
        private string trackName = string.Empty;

        /// <summary>
        /// Creates the flowchart.
        /// </summary>
        public CurriculumFlowchart()
        {
            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
            Size = GetPreferredSize(Size.Empty);
        }

        /// <summary>
        /// Shows the curriculum of a track.
        /// </summary>
        public void SetCurriculum(string track, IEnumerable<Course> curriculum)
        {
            trackName = track ?? string.Empty;
            List<Course> courses = (curriculum ?? Enumerable.Empty<Course>()).ToList();
            Dictionary<Guid, int> years = CurriculumLayout.AssignYears(courses);
            columns = EmptyColumns();
            foreach (Course course in courses.OrderBy(c => c.IsCore() ? 0 : 1).ThenBy(c => c.Code))
            {
                int year;
                if (!years.TryGetValue(course.Id, out year))
                {
                    year = 1;
                }
                columns[year - 1].Add(course);
            }
            Size = GetPreferredSize(Size.Empty);
            Invalidate();
        }

        /// <summary>
        /// Returns the size needed to show every column.
        /// </summary>
        public override Size GetPreferredSize(Size proposedSize)
        {
            int rows = Math.Max(1, columns.Max(c => c.Count));
            int width = CurriculumLayout.Years * BoxWidth + (CurriculumLayout.Years - 1) * ColumnGap + 8;
            int height = HeaderHeight + rows * (BoxHeight + RowGap) + LegendHeight;
            return new Size(width, height);
        }

        /// <summary>
        /// Releases the flowchart fonts.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                headerFont.Dispose();
                codeFont.Dispose();
                nameFont.Dispose();
                arrowFont.Dispose();
                pillFont.Dispose();
                noteFont.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Draws the year columns, course boxes and requisite arrows.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            int rows = Math.Max(1, columns.Max(c => c.Count));

            for (int year = 0; year < CurriculumLayout.Years; year++)
            {
                int x = year * (BoxWidth + ColumnGap);
                TextRenderer.DrawText(g, "YEAR " + (year + 1), headerFont, new Rectangle(x, 4, BoxWidth, 20), Theme.Sub, flags);

                for (int row = 0; row < columns[year].Count; row++)
                {
                    Course course = columns[year][row];
                    Rectangle face = new Rectangle(x, HeaderHeight + row * (BoxHeight + RowGap), BoxWidth - 6, BoxHeight - 6);
                    Theme.DrawBox(g, face, 5, course.IsCore() ? Theme.InfoSoft : Pill.PurpleSoft, Theme.Main, Theme.Main);
                    TextRenderer.DrawText(g, course.Code, codeFont, new Rectangle(face.X + 14, face.Y + 9, face.Width - 24, 18), Theme.Main, flags);
                    TextRenderer.DrawText(g, course.Name, nameFont, new Rectangle(face.X + 14, face.Y + 29, face.Width - 24, 22), Theme.Main, flags);
                }

                if (year < CurriculumLayout.Years - 1 && columns[year].Count > 0 && columns[year + 1].Count > 0)
                {
                    int middleRow = Math.Min(columns[year].Count, columns[year + 1].Count) > 1 ? 1 : 0;
                    int y = HeaderHeight + middleRow * (BoxHeight + RowGap) + (BoxHeight - 6) / 2 - 12;
                    TextRenderer.DrawText(g, "→", arrowFont, new Rectangle(x + BoxWidth, y, ColumnGap - 6, 24), Theme.Main,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }

            int legendY = HeaderHeight + rows * (BoxHeight + RowGap) + 6;
            Rectangle core = Pill.Draw(g, new Rectangle(0, legendY, 120, 32), "Core", pillFont, Theme.InfoSoft);
            Rectangle track = Pill.Draw(g, new Rectangle(core.Right + 16, legendY, 260, 32),
                trackName + " track", pillFont, Pill.PurpleSoft);
            TextRenderer.DrawText(g, "Columns follow prerequisite order", noteFont,
                new Rectangle(track.Right + 20, legendY, 360, 32), Theme.Sub, flags | TextFormatFlags.VerticalCenter);
        }

        /// <summary>
        /// Returns four empty year columns.
        /// </summary>
        private static List<Course>[] EmptyColumns()
        {
            List<Course>[] result = new List<Course>[CurriculumLayout.Years];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = new List<Course>();
            }
            return result;
        }
    }
}
