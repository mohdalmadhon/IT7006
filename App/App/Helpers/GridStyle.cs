using System.Drawing;
using System.Windows.Forms;

namespace App.Helpers
{
    public static class GridStyle
    {
        public static DataGridView Create(params string[] headers)
        {
            DataGridView grid = new DataGridView();
            Apply(grid);
            foreach (string header in headers)
            {
                grid.Columns.Add(header.Replace(" ", string.Empty), header.ToUpperInvariant());
            }
            return grid;
        }

        public static void Apply(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Theme.Surface;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(222, 222, 222);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 34;
            grid.RowTemplate.Height = 34;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Background;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Sub;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Background;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Sub;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.Mono(8f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            grid.DefaultCellStyle.BackColor = Theme.Surface;
            grid.DefaultCellStyle.ForeColor = Theme.Main;
            grid.DefaultCellStyle.SelectionBackColor = Theme.InfoSoft;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Main;
            grid.DefaultCellStyle.Font = Theme.Sans(9.75f);
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        }

        public static void UseMonoFont(DataGridView grid, params int[] columnIndexes)
        {
            foreach (int index in columnIndexes)
            {
                if (index >= 0 && index < grid.Columns.Count)
                {
                    grid.Columns[index].DefaultCellStyle.Font = Theme.Mono(9f, FontStyle.Bold);
                }
            }
        }
    }
}
