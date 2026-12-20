using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace App.Helpers
{
    /// <summary>
    /// Creates and styles data grids so every table in the app looks the same.
    /// </summary>
    public static class GridStyle
    {
        /// <summary>
        /// Creates a read-only grid with the given column headers.
        /// </summary>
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

        /// <summary>
        /// Applies the SCAIS style, including row hover, to a grid.
        /// </summary>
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
            grid.GridColor = Theme.Line;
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

            grid.CellMouseEnter += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < grid.Rows.Count)
                {
                    grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Theme.Hover;
                }
            };
            grid.CellMouseLeave += (sender, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < grid.Rows.Count)
                {
                    grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Empty;
                }
            };
        }

        /// <summary>
        /// Shows the given columns in the monospace font.
        /// </summary>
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

        /// <summary>
        /// Draws the given columns as coloured status pills.
        /// </summary>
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

        /// <summary>
        /// Adds a button column that runs an action for the clicked row. Returns the column index.
        /// </summary>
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

        /// <summary>
        /// Adds a checkbox column. isEnabled can stop some rows from being ticked.
        /// </summary>
        public static void UseCheckBoxes(DataGridView grid, int columnIndex, Func<DataGridViewRow, bool> isChecked,
            Func<DataGridViewRow, bool> isEnabled, Action<DataGridViewRow> toggle)
        {
            DataGridViewColumn column = grid.Columns[columnIndex];
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            column.Width = 52;
            column.Resizable = DataGridViewTriState.False;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.HeaderText = string.Empty;

            grid.CellPainting += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != columnIndex)
                {
                    return;
                }
                PaintCellBackground(e);
                DataGridViewRow row = grid.Rows[e.RowIndex];
                bool enabled = isEnabled == null || isEnabled(row);
                bool ticked = isChecked(row);
                Rectangle box = new Rectangle(e.CellBounds.X + 14, e.CellBounds.Y + (e.CellBounds.Height - 20) / 2, 20, 20);
                Color border = enabled ? Theme.Main : Theme.Blend(Theme.Main, Theme.Surface, 0.6f);
                Color fill = ticked ? (enabled ? Theme.Accent : Theme.Disabled(Theme.Accent)) : Theme.Surface;
                Theme.DrawBox(e.Graphics, box, 0, fill, border, border);
                if (ticked)
                {
                    using (Pen pen = new Pen(Color.White, 2.4f))
                    {
                        e.Graphics.DrawLines(pen, new[]
                        {
                            new Point(box.X + 5, box.Y + 10),
                            new Point(box.X + 9, box.Y + 14),
                            new Point(box.X + 15, box.Y + 6)
                        });
                    }
                }
                e.Handled = true;
            };

            grid.CellClick += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != columnIndex)
                {
                    return;
                }
                DataGridViewRow row = grid.Rows[e.RowIndex];
                if (isEnabled == null || isEnabled(row))
                {
                    toggle(row);
                    grid.InvalidateRow(e.RowIndex);
                }
            };
        }

        /// <summary>
        /// Paints the cell background before custom drawing.
        /// </summary>
        private static void PaintCellBackground(DataGridViewCellPaintingEventArgs e)
        {
            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            using (SolidBrush brush = new SolidBrush(selected ? e.CellStyle.SelectionBackColor : e.CellStyle.BackColor))
            {
                e.Graphics.FillRectangle(brush, e.CellBounds);
            }
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
        }

        /// <summary>
        /// Shows a message in the grid when it has no rows.
        /// </summary>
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

        /// <summary>
        /// Returns the object stored in a row's Tag, or null.
        /// </summary>
        public static T TagOf<T>(DataGridViewRow row) where T : class
        {
            return row == null ? null : row.Tag as T;
        }
    }
}
