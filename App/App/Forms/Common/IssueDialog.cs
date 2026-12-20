using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using App.Helpers;

namespace App.Forms.Common
{
    /// <summary>
    /// Shows a problem to the user with an alert and an optional list of details.
    /// </summary>
    public class IssueDialog : BrutalDialog
    {
        /// <summary>
        /// Creates the dialog with an alert and details.
        /// </summary>
        public IssueDialog(string title, AlertKind kind, string alertTitle, string alertDetails,
            string firstHeader, string secondHeader, IEnumerable<KeyValuePair<string, string>> rows,
            string note, string cancelText, string confirmText, bool danger)
            : base(title, confirmText, 780)
        {
            SecondaryAction.Text = cancelText;
            if (string.IsNullOrEmpty(confirmText))
            {
                PrimaryAction.Visible = false;
            }
            PrimaryAction.FillColor = danger ? Theme.Danger : Theme.Accent;

            int left = 32;
            int width = ClientSize.Width - 64;
            int y = 22;

            AlertBox alert = new AlertBox
            {
                Kind = kind,
                Title = alertTitle,
                Details = alertDetails,
                Bounds = new Rectangle(left, y, width, 78)
            };
            Body.Controls.Add(alert);
            y += 96;

            List<KeyValuePair<string, string>> list = rows == null
                ? new List<KeyValuePair<string, string>>()
                : new List<KeyValuePair<string, string>>(rows);
            if (list.Count > 0)
            {
                DataGridView grid = GridStyle.Create(firstHeader ?? "Course", secondHeader ?? "Details");
                grid.Dock = DockStyle.None;
                grid.RowTemplate.Height = 40;
                GridStyle.UseMonoFont(grid, 0);
                grid.Columns[1].FillWeight = 160;
                foreach (KeyValuePair<string, string> row in list)
                {
                    grid.Rows.Add(row.Key, row.Value);
                }
                int height = grid.ColumnHeadersHeight + list.Count * grid.RowTemplate.Height + 4;
                grid.Bounds = new Rectangle(left, y, width, height);
                Body.Controls.Add(grid);
                y += height + 14;
            }

            if (!string.IsNullOrEmpty(note))
            {
                Label noteLabel = new Label
                {
                    Text = note,
                    Font = Theme.Mono(8f),
                    ForeColor = Theme.Sub,
                    BackColor = Theme.Surface,
                    Bounds = new Rectangle(left, y, width, 36)
                };
                Body.Controls.Add(noteLabel);
                y += 40;
            }

            BodyHeight = y + 8;
        }
    }
}
