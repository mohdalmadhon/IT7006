using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    public class DashboardPage : UserControl
    {
        private readonly TableLayoutPanel layout = new TableLayoutPanel();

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

        protected void AddRow(Control control, RowStyle style)
        {
            control.Dock = DockStyle.Fill;
            layout.RowStyles.Add(style);
            layout.RowCount = layout.RowStyles.Count;
            layout.Controls.Add(control, 0, layout.RowCount - 1);
        }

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

        protected static Panel Spacer(int height)
        {
            return new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                BackColor = Theme.Surface
            };
        }
    }
}
