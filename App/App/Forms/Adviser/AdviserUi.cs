using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Helpers;
using App.Models;

namespace App.Forms.Adviser
{
    /// <summary>
    /// An item for combo boxes and checked lists: shows Text and keeps Value.
    /// </summary>
    internal sealed class ListItem
    {
        public ListItem(string text, object value)
        {
            Text = text;
            Value = value;
        }

        public string Text { get; private set; }

        public object Value { get; private set; }

        public override string ToString()
        {
            return Text;
        }
    }

    /// <summary>
    /// Controls shared by the adviser screens, built from the project's Theme and Brutal
    /// controls so they look like the login and home screens.
    /// Docked controls are laid out in reverse order of adding, which is why the screens
    /// add the filling control first and then the rows above it from the bottom up.
    /// </summary>
    internal static class AdviserUi
    {
        private const int CardShadow = 6;

        /// <summary>
        /// A read-only, full-row-select table with the given column headers.
        /// </summary>
        public static DataGridView CreateGrid(params string[] headers)
        {
            Font cellFont = Theme.Sans(9.5f);
            Font headerFont = Theme.Mono(8.5f, FontStyle.Bold);
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                BackgroundColor = Theme.Surface,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Theme.Blend(Theme.Main, Color.White, 0.8f),
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 34,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            };
            grid.DefaultCellStyle.Font = cellFont;
            grid.DefaultCellStyle.ForeColor = Theme.Main;
            grid.DefaultCellStyle.BackColor = Theme.Surface;
            grid.DefaultCellStyle.SelectionBackColor = Theme.InfoSoft;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Main;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle.Padding = new Padding(4, 6, 4, 6);
            grid.ColumnHeadersDefaultCellStyle.Font = headerFont;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Background;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Sub;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Background;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Sub;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            foreach (string header in headers)
            {
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = header.ToUpperInvariant(),
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }
            // the grid doesn't own the fonts it was given, so dispose them with it
            grid.Disposed += (sender, e) =>
            {
                cellFont.Dispose();
                headerFont.Dispose();
            };
            return grid;
        }

        /// <summary>
        /// A white card with the project's border and shadow around content, with an optional title.
        /// </summary>
        public static BrutalPanel Card(string title, Control content)
        {
            BrutalPanel card = new BrutalPanel
            {
                Dock = DockStyle.Fill,
                ShadowOffset = CardShadow,
                Padding = new Padding(18, 12, 18 + CardShadow, 14 + CardShadow),
                Margin = new Padding(0, 0, 14, 14)
            };
            content.Dock = DockStyle.Fill;
            card.Controls.Add(content);
            if (!string.IsNullOrEmpty(title))
            {
                card.Controls.Add(new Label
                {
                    Text = title,
                    Dock = DockStyle.Top,
                    Height = 36,
                    Font = Theme.Heading(13f),
                    ForeColor = Theme.Main,
                    BackColor = Theme.Surface,
                    TextAlign = ContentAlignment.MiddleLeft
                });
            }
            return card;
        }

        /// <summary>
        /// A white panel for stacking controls inside a card.
        /// </summary>
        public static Panel Surface()
        {
            return new Panel { BackColor = Theme.Surface, Dock = DockStyle.Fill };
        }

        public static AlertBox Alert(AlertKind kind, string title, string details)
        {
            return new AlertBox
            {
                Kind = kind,
                Title = title,
                Details = details,
                Dock = DockStyle.Top,
                Height = 66
            };
        }

        /// <summary>
        /// A panel holding just one alert, used for empty lists and load errors.
        /// </summary>
        public static Panel Message(AlertKind kind, string title, string details)
        {
            Panel panel = Surface();
            panel.Controls.Add(Alert(kind, title, details));
            return panel;
        }

        public static Label Caption(string text)
        {
            return new Label
            {
                Text = text.ToUpperInvariant(),
                Dock = DockStyle.Top,
                Height = 28,
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.BottomLeft
            };
        }

        public static Label Text(string text, int height)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = height,
                Font = Theme.Sans(10f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface
            };
        }

        public static Panel Spacer(int height)
        {
            return new Panel { Dock = DockStyle.Top, Height = height, BackColor = Theme.Surface };
        }

        /// <summary>
        /// The red line a dialog uses to say what is wrong with the input.
        /// </summary>
        public static Label ErrorLabel()
        {
            return new Label
            {
                Dock = DockStyle.Top,
                Height = 26,
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ForeColor = Theme.Error,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        /// <summary>
        /// A row of controls across the top of a screen (tabs, or a label and drop-down).
        /// </summary>
        public static FlowLayoutPanel Toolbar(int height)
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = height,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Theme.Background
            };
        }

        /// <summary>
        /// The small caption in front of a toolbar drop-down, such as STUDENT or SEMESTER.
        /// </summary>
        public static Label ToolbarLabel(string text, int top)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Margin = new Padding(0, top, 8, 0),
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Background
            };
        }

        public static ComboBox DropDown(int width)
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = width,
                Font = Theme.Sans(10.5f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface,
                FlatStyle = FlatStyle.Flat
            };
        }

        public static BrutalButton PrimaryButton(string text, int width)
        {
            return new BrutalButton { Text = text, Width = width, Height = 48, FillColor = Theme.Accent, TextColor = Color.White };
        }

        public static BrutalButton SecondaryButton(string text, int width)
        {
            return new BrutalButton { Text = text, Width = width, Height = 48, FillColor = Theme.Surface, TextColor = Theme.Main };
        }

        public static BrutalButton DangerButton(string text, int width)
        {
            return new BrutalButton { Text = text, Width = width, Height = 48, FillColor = Theme.Danger, TextColor = Color.White };
        }

        /// <summary>
        /// A multi-line box for adviser remarks, limited to the 500 characters course_plan.adviser_remarks holds.
        /// </summary>
        public static TextBox RemarksBox()
        {
            return new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 500,
                Dock = DockStyle.Top,
                Height = 96,
                Font = Theme.Sans(10f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        /// <summary>
        /// Removes and disposes everything inside a container before a screen is rebuilt.
        /// </summary>
        public static void ClearControls(Control parent)
        {
            Control[] old = parent.Controls.Cast<Control>().ToArray();
            parent.Controls.Clear();
            foreach (Control control in old)
            {
                control.Dispose();
            }
        }

        /// <summary>
        /// True for the exceptions that mean the database couldn't be reached or read
        /// (the same ones ScaisContext catches).
        /// </summary>
        public static bool IsDataError(Exception ex)
        {
            return ex is SqlException || ex is InvalidOperationException || ex is ConfigurationErrorsException;
        }

        public static void ShowDataError(IWin32Window owner, string action, Exception ex)
        {
            MessageBox.Show(owner,
                "Couldn't " + action + ". Make sure SQL Server LocalDB is running and try again.\n\n" + ex.Message,
                "SCAIS - Database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        public static string RecordStatusText(EnrollmentStatus status)
        {
            switch (status)
            {
                case EnrollmentStatus.Completed:
                    return "COMPLETED";
                case EnrollmentStatus.InProgress:
                    return "IN PROGRESS";
                case EnrollmentStatus.Failed:
                    return "FAILED";
                default:
                    return "PENDING";
            }
        }

        public static string CourseText(AdviserCourse course)
        {
            return course.Code + "  " + course.Name;
        }
    }
}
