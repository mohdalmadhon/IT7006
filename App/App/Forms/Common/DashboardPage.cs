using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data;
using App.Helpers;

namespace App.Forms.Common
{
    /// <summary>
    /// Base class for every dashboard page. Provides a vertical layout and helpers for cards, stats and alerts.
    /// </summary>
    public class DashboardPage : UserControl
    {
        private readonly TableLayoutPanel layout = new TableLayoutPanel();

        /// <summary>
        /// Creates the page layout.
        /// </summary>
        public DashboardPage()
        {
            BackColor = Theme.Background;
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Theme.Background;
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.RowCount = 0;
            Controls.Add(layout);
        }

        protected DashboardShell Shell
        {
            get { return FindForm() as DashboardShell; }
        }

        /// <summary>
        /// Adds a control as a new row of the page.
        /// </summary>
        protected void AddRow(Control control, RowStyle style)
        {
            control.Dock = DockStyle.Fill;
            layout.RowStyles.Add(style);
            layout.RowCount = layout.RowStyles.Count;
            layout.Controls.Add(control, 0, layout.RowCount - 1);
        }

        /// <summary>
        /// Removes every row so the page can be rebuilt.
        /// </summary>
        protected void ClearRows()
        {
            layout.SuspendLayout();
            foreach (Control old in layout.Controls.Cast<Control>().ToList())
            {
                layout.Controls.Remove(old);
                old.Dispose();
            }
            layout.RowStyles.Clear();
            layout.RowCount = 0;
            layout.ResumeLayout(true);
        }

        /// <summary>
        /// Adds a toolbar row at the top of the page.
        /// </summary>
        protected void AddToolbar(ToolbarPanel toolbar)
        {
            toolbar.Margin = new Padding(0, 0, 0, 18);
            AddRow(toolbar, new RowStyle(SizeType.Absolute, 64f + 18f));
        }

        /// <summary>
        /// Adds a row with a fixed height and a gap below it.
        /// </summary>
        protected void AddFixed(Control control, float height, int gapBelow)
        {
            control.Margin = new Padding(0, 0, 0, gapBelow);
            AddRow(control, new RowStyle(SizeType.Absolute, height + gapBelow));
        }

        /// <summary>
        /// Adds a row that fills the remaining height.
        /// </summary>
        protected void AddFill(Control control)
        {
            control.Margin = new Padding(0);
            AddRow(control, new RowStyle(SizeType.Percent, 100f));
        }

        /// <summary>
        /// Adds a row of stat cards of equal width.
        /// </summary>
        protected void AddStats(params StatCard[] cards)
        {
            TableLayoutPanel row = new TableLayoutPanel
            {
                BackColor = Theme.Background,
                ColumnCount = cards.Length,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 20)
            };
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            for (int i = 0; i < cards.Length; i++)
            {
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cards.Length));
                cards[i].Dock = DockStyle.Fill;
                cards[i].Margin = new Padding(0, 0, i < cards.Length - 1 ? 18 : 0, 0);
                row.Controls.Add(cards[i], i, 0);
            }
            AddRow(row, new RowStyle(SizeType.Absolute, 146f));
        }

        /// <summary>
        /// Adds two cards side by side; leftPercent sets the left card's width.
        /// </summary>
        protected void AddColumns(float leftPercent, Control left, Control right)
        {
            TableLayoutPanel row = new TableLayoutPanel
            {
                BackColor = Theme.Background,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, leftPercent));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f - leftPercent));
            left.Dock = DockStyle.Fill;
            right.Dock = DockStyle.Fill;
            left.Margin = new Padding(0, 0, 18, 0);
            right.Margin = new Padding(0);
            row.Controls.Add(left, 0, 0);
            row.Controls.Add(right, 1, 0);
            AddRow(row, new RowStyle(SizeType.Percent, 100f));
        }

        /// <summary>
        /// Adds several cards side by side with equal widths.
        /// </summary>
        protected void AddEqualColumns(params Control[] cards)
        {
            TableLayoutPanel row = new TableLayoutPanel
            {
                BackColor = Theme.Background,
                ColumnCount = cards.Length,
                RowCount = 1,
                Margin = new Padding(0)
            };
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            for (int i = 0; i < cards.Length; i++)
            {
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cards.Length));
                cards[i].Dock = DockStyle.Fill;
                cards[i].Margin = new Padding(0, 0, i < cards.Length - 1 ? 18 : 0, 0);
                row.Controls.Add(cards[i], i, 0);
            }
            AddRow(row, new RowStyle(SizeType.Percent, 100f));
        }

        /// <summary>
        /// Asks the dashboard to update the heading if the page provides its own.
        /// </summary>
        protected void RefreshHeading()
        {
            IPageHeading heading = this as IPageHeading;
            DashboardShell shell = Shell;
            if (heading != null && shell != null)
            {
                shell.UpdateHeading(heading.Heading, heading.Subtitle);
            }
        }

        /// <summary>
        /// Runs database work and shows a friendly error if it fails. Returns true if the work succeeded.
        /// </summary>
        protected bool TryRun(string context, Action work)
        {
            Cursor previous = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                work();
                return true;
            }
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, context);
                MessageBox.Show(FindForm(), ex.Message, "SCAIS - " + context, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            finally
            {
                Cursor.Current = previous;
            }
        }

        /// <summary>
        /// Creates a stat card with a caption, value and note.
        /// </summary>
        protected static StatCard Stat(string caption, string value, string note)
        {
            return new StatCard
            {
                Caption = caption,
                Value = value,
                Note = note,
                BackColor = Theme.Background
            };
        }

        /// <summary>
        /// Creates a stat card that opens another page when clicked.
        /// </summary>
        protected static StatCard Stat(string caption, string value, string note, Action open)
        {
            StatCard card = Stat(caption, value, note);
            if (open != null)
            {
                card.Clickable = true;
                card.Click += (sender, e) => open();
            }
            return card;
        }

        /// <summary>
        /// Shows a short confirmation message in the corner of the window.
        /// </summary>
        protected void Toast(string title, string details)
        {
            DashboardShell.ShowToastFrom(this, title, details, AlertKind.Success);
        }

        /// <summary>
        /// Creates a card with a title around the given content.
        /// </summary>
        protected static CardPanel Card(string title, Control content)
        {
            CardPanel card = new CardPanel
            {
                Title = title,
                BackColor = Theme.Background
            };
            content.Dock = DockStyle.Fill;
            card.Body.Controls.Add(content);
            return card;
        }

        /// <summary>
        /// Creates an alert box of the given kind.
        /// </summary>
        protected static AlertBox Alert(AlertKind kind, string title, string details)
        {
            return new AlertBox
            {
                Kind = kind,
                Title = title,
                Details = details,
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Theme.Surface
            };
        }

        /// <summary>
        /// Creates an empty spacer of the given height.
        /// </summary>
        protected static Panel Spacer(int height)
        {
            return new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                BackColor = Theme.Surface
            };
        }

        /// <summary>
        /// Creates a filled main-action button.
        /// </summary>
        protected static BrutalButton PrimaryButton(string text)
        {
            BrutalButton button = new BrutalButton
            {
                Text = text,
                Font = Theme.Mono(9f, FontStyle.Bold),
                Height = 48,
                BackColor = Theme.Background
            };
            button.Width = TextRenderer.MeasureText(text, button.Font).Width + 48;
            return button;
        }

        /// <summary>
        /// Creates an outlined secondary button.
        /// </summary>
        protected static BrutalButton SecondaryButton(string text)
        {
            BrutalButton button = PrimaryButton(text);
            button.FillColor = Theme.Surface;
            button.TextColor = Theme.Main;
            return button;
        }

        /// <summary>
        /// Creates a search box. Ctrl+F moves the cursor to it.
        /// </summary>
        protected static BrutalTextBox SearchBox(string placeholder)
        {
            return new BrutalTextBox
            {
                Placeholder = "⌕  " + placeholder + "   (Ctrl+F)",
                BackColor = Theme.Background,
                SurroundColor = Theme.Background,
                IsSearchBox = true
            };
        }

        /// <summary>
        /// Returns true if the search text is empty or appears in any of the values (ignoring case).
        /// </summary>
        protected static bool Matches(string search, params string[] values)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return true;
            }
            string term = search.Trim();
            return values.Any(v => v != null && v.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
