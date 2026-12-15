using System;
using System.Collections.Generic;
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
            grid.ScrollBars = ScrollBars.Vertical;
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

        public static void UsePills(DataGridView grid, params int[] columnIndexes)
        {
            HashSet<int> columns = new HashSet<int>(columnIndexes);
            Font font = Theme.Mono(7.5f, FontStyle.Bold);
            grid.Disposed += (sender, e) => font.Dispose();
            grid.CellPainting += (sender, e) =>
            {
                if (e.RowIndex < 0 || !columns.Contains(e.ColumnIndex))
                {
                    return;
                }

                string text = Convert.ToString(e.Value);
                if (string.IsNullOrWhiteSpace(text) || text == "-")
                {
                    return;
                }

                PaintCellBackground(e);
                Rectangle area = new Rectangle(e.CellBounds.X + 6, e.CellBounds.Y, e.CellBounds.Width - 12, e.CellBounds.Height);
                Pill.Draw(e.Graphics, area, text, font);
                e.Handled = true;
            };
        }

        public static int AddAction(DataGridView grid, string text, Color fill, Color textColor, int width, Action<DataGridViewRow> onClick)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
            {
                Name = "Action" + grid.Columns.Count,
                HeaderText = string.Empty,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = width,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Resizable = DataGridViewTriState.False
            };
            int index = grid.Columns.Add(column);
            Font font = Theme.Mono(7.5f, FontStyle.Bold);
            grid.Disposed += (sender, e) => font.Dispose();

            grid.CellPainting += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != index)
                {
                    return;
                }
                PaintCellBackground(e);
                Rectangle face = new Rectangle(e.CellBounds.X + 4, e.CellBounds.Y + (e.CellBounds.Height - 30) / 2,
                    e.CellBounds.Width - 12, 26);
                Theme.DrawBox(e.Graphics, face, 3, fill, Theme.Main, Theme.Main);
                TextRenderer.DrawText(e.Graphics, text, font, face, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                e.Handled = true;
            };

            grid.CellClick += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == index)
                {
                    onClick(grid.Rows[e.RowIndex]);
                }
            };

            grid.CellMouseEnter += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == index)
                {
                    grid.Cursor = Cursors.Hand;
                }
            };

            grid.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == index)
                {
                    grid.Cursor = Cursors.Default;
                }
            };

            return index;
        }

        private static void PaintCellBackground(DataGridViewCellPaintingEventArgs e)
        {
            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            using (SolidBrush brush = new SolidBrush(selected ? e.CellStyle.SelectionBackColor : e.CellStyle.BackColor))
            {
                e.Graphics.FillRectangle(brush, e.CellBounds);
            }
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
        }

        public static void ShowWhenEmpty(DataGridView grid, Func<string> message)
        {
            Font font = Theme.Mono(9f, FontStyle.Bold);
            grid.Disposed += (sender, e) => font.Dispose();
            grid.Paint += (sender, e) =>
            {
                if (grid.Rows.Count > 0)
                {
                    return;
                }
                Rectangle area = new Rectangle(0, grid.ColumnHeadersHeight + 20, grid.ClientSize.Width, 30);
                TextRenderer.DrawText(e.Graphics, message(), font, area, Theme.Sub,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            };
            grid.RowsRemoved += (sender, e) => grid.Invalidate();
            grid.RowsAdded += (sender, e) => grid.Invalidate();
        }

        public static T TagOf<T>(DataGridViewRow row) where T : class
        {
            return row == null ? null : row.Tag as T;
        }
    }
}
