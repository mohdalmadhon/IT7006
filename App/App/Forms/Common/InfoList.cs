using System.Drawing;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    /// <summary>
    /// A two-column list of captions and values.
    /// </summary>
    public class InfoList : TableLayoutPanel
    {
        public const int RowHeight = 28;

        /// <summary>
        /// Creates an empty list.
        /// </summary>
        public InfoList()
        {
            BackColor = Theme.Surface;
            ColumnCount = 2;
            ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140f));
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            Margin = new Padding(0);
            Padding = new Padding(0);
            Height = 0;
        }

        /// <summary>
        /// Adds a caption and value row and returns the value label.
        /// </summary>
        public Label AddRow(string caption, string value)
        {
            int row = RowCount;
            RowCount = row + 1;
            RowStyles.Add(new RowStyle(SizeType.Absolute, RowHeight));
            Controls.Add(new Label
            {
                Text = (caption ?? string.Empty).ToUpperInvariant(),
                Font = Theme.Mono(8f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, row);
            Label valueLabel = new Label
            {
                Text = value ?? string.Empty,
                Font = Theme.Sans(10f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface,
                Dock = DockStyle.Fill,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Controls.Add(valueLabel, 1, row);
            Height = RowCount * RowHeight;
            return valueLabel;
        }
    }
}
