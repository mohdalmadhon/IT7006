using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// A list of courses with a status pill on each row.
    /// </summary>
    public class CourseList : Panel
    {
        private readonly Font emptyFont = Theme.Mono(8.5f, FontStyle.Bold);
        private string emptyText = "Nothing here yet";

        /// <summary>
        /// Creates the list.
        /// </summary>
        public CourseList()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
            AutoScroll = true;
        }

        public string EmptyText
        {
            get { return emptyText; }
            set { emptyText = value ?? string.Empty; Invalidate(); }
        }

        /// <summary>
        /// Replaces the rows in the list.
        /// </summary>
        public void SetItems(IEnumerable<CourseListItem> items)
        {
            SuspendLayout();
            while (Controls.Count > 0)
            {
                Control old = Controls[0];
                Controls.RemoveAt(0);
                old.Dispose();
            }

            List<CourseListItem> list = new List<CourseListItem>(items);
            for (int i = list.Count - 1; i >= 0; i--)
            {
                Controls.Add(new Row(list[i]) { Dock = DockStyle.Top, Height = 64 });
            }
            ResumeLayout(true);
            Invalidate();
        }

        /// <summary>
        /// Releases the list font.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                emptyFont.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Draws the empty message when there are no rows.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Controls.Count == 0)
            {
                TextRenderer.DrawText(e.Graphics, emptyText, emptyFont, new Rectangle(0, 10, Width, 24), Theme.Sub,
                    TextFormatFlags.Left | TextFormatFlags.SingleLine);
            }
        }

        /// <summary>
        /// One row of the course list.
        /// </summary>
        private class Row : Control
        {
            private readonly CourseListItem item;
            private readonly Font codeFont = Theme.Mono(8.5f, FontStyle.Bold);
            private readonly Font nameFont = Theme.Sans(10f);
            private readonly Font pillFont = Theme.Mono(7.5f, FontStyle.Bold);

            /// <summary>
            /// Creates a row for one course.
            /// </summary>
            public Row(CourseListItem item)
            {
                this.item = item;
                SetStyle(ControlStyles.UserPaint
                    | ControlStyles.AllPaintingInWmPaint
                    | ControlStyles.OptimizedDoubleBuffer
                    | ControlStyles.ResizeRedraw, true);
                BackColor = Theme.Surface;
            }

            /// <summary>
            /// Releases the row fonts.
            /// </summary>
            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    codeFont.Dispose();
                    nameFont.Dispose();
                    pillFont.Dispose();
                }
                base.Dispose(disposing);
            }

            /// <summary>
            /// Draws the course code, name, status pill and divider.
            /// </summary>
            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.Clear(BackColor);

                Size pillSize = TextRenderer.MeasureText(g, item.Status.ToUpperInvariant(), pillFont, Size.Empty,
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                int pillWidth = pillSize.Width + 24;
                int textWidth = Width - pillWidth - 16;
                TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;

                TextRenderer.DrawText(g, item.Code, codeFont, new Rectangle(0, 10, textWidth, 18), Theme.Main, flags);
                TextRenderer.DrawText(g, item.Name, nameFont, new Rectangle(0, 30, textWidth, 22), Theme.Main, flags);
                Pill.Draw(g, new Rectangle(Width - pillWidth - 2, 14, pillWidth, 32), item.Status, pillFont);

                using (Pen pen = new Pen(Theme.Line))
                {
                    g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
                }
            }
        }
    }

    /// <summary>
    /// One course shown in a CourseList.
    /// </summary>
    public class CourseListItem
    {
        /// <summary>
        /// Creates a list item.
        /// </summary>
        public CourseListItem(string code, string name, string status)
        {
            Code = code ?? string.Empty;
            Name = name ?? string.Empty;
            Status = status ?? string.Empty;
        }

        public string Code { get; }

        public string Name { get; }

        public string Status { get; }
    }
}
