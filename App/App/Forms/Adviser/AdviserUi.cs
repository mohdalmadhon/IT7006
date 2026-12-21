using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using App.Helpers;
using App.Models;

namespace App.Forms.Adviser
{
    /// <summary>
    /// A list item that shows text and carries a value (used in combo boxes and checked lists).
    /// </summary>
    internal sealed class ListItem
    {
        public ListItem(string text, object value)
        {
            Text = text ?? string.Empty;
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
    /// Small building blocks shared by the adviser screens, styled with the project's Theme
    /// and Brutal controls so they match the login and home screens.
    /// </summary>
    internal static class AdviserUi
    {
        /// <summary>Shadow offset used by cards (the same as the home screen card).</summary>
        public const int CardShadow = 6;

        /// <summary>
        /// Creates a read-only table with the given column headers. Long text wraps.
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
                AllowUserToOrderColumns = false,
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
            foreach (string header in headers ?? new string[0])
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
                {
                    HeaderText = (header ?? string.Empty).ToUpperInvariant(),
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                grid.Columns.Add(column);
            }
            grid.Disposed += (sender, e) =>
            {
                cellFont.Dispose();
                headerFont.Dispose();
            };
            return grid;
        }

        /// <summary>
        /// Wraps content in a white card with the project's border and shadow, with an optional title.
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
            // Docked controls are laid out in reverse order of adding: add the filling content first.
            if (content != null)
            {
                content.Dock = DockStyle.Fill;
                card.Controls.Add(content);
            }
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
        /// Creates a panel with the card background, used to stack controls inside a card.
        /// </summary>
        public static Panel Surface()
        {
            return new Panel { BackColor = Theme.Surface, Dock = DockStyle.Fill };
        }

        /// <summary>
        /// Creates an alert docked to the top.
        /// </summary>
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
        /// Creates a small upper-case caption docked to the top.
        /// </summary>
        public static Label Caption(string text)
        {
            return new Label
            {
                Text = (text ?? string.Empty).ToUpperInvariant(),
                Dock = DockStyle.Top,
                Height = 28,
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.BottomLeft
            };
        }

        /// <summary>
        /// Creates a wrapping text label docked to the top.
        /// </summary>
        public static Label Text(string text, int height)
        {
            return new Label
            {
                Text = text ?? string.Empty,
                Dock = DockStyle.Top,
                Height = height,
                Font = Theme.Sans(10f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface
            };
        }

        /// <summary>
        /// Creates a transparent spacer docked to the top.
        /// </summary>
        public static Panel Spacer(int height)
        {
            return new Panel { Dock = DockStyle.Top, Height = height, BackColor = Theme.Surface };
        }

        /// <summary>Main action button (accent colour).</summary>
        public static BrutalButton PrimaryButton(string text, int width)
        {
            return new BrutalButton { Text = text, Width = width, Height = 48, FillColor = Theme.Accent, TextColor = Color.White };
        }

        /// <summary>Secondary button (white with dark text).</summary>
        public static BrutalButton SecondaryButton(string text, int width)
        {
            return new BrutalButton { Text = text, Width = width, Height = 48, FillColor = Theme.Surface, TextColor = Theme.Main };
        }

        /// <summary>Button for a negative action (danger colour).</summary>
        public static BrutalButton DangerButton(string text, int width)
        {
            return new BrutalButton { Text = text, Width = width, Height = 48, FillColor = Theme.Danger, TextColor = Color.White };
        }

        /// <summary>
        /// Styles a drop-down list the way the adviser screens use it.
        /// </summary>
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

        /// <summary>
        /// Creates a multi-line text box for remarks, limited to the length of course_plan.adviser_remarks.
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
        /// True for the errors that mean the database couldn't be read or written.
        /// </summary>
        public static bool IsDataError(Exception ex)
        {
            return ex is SqlException || ex is InvalidOperationException || ex is ConfigurationErrorsException;
        }

        /// <summary>
        /// Tells the adviser that a database action failed.
        /// </summary>
        public static void ShowDataError(IWin32Window owner, string action, Exception ex)
        {
            MessageBox.Show(owner,
                "Couldn't " + action + ". Make sure SQL Server LocalDB is running and try again.\n\n" + ex.Message,
                "SCAIS - Database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Upper-case text for an enrollment status.
        /// </summary>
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

        /// <summary>
        /// Upper-case text for a plan's decision.
        /// </summary>
        public static string PlanStatusText(CoursePlan plan)
        {
            if (plan == null || plan.Status == null)
            {
                return "WAITING FOR REVIEW";
            }
            return plan.Status == PlanStatus.Approved ? "APPROVED" : "DECLINED";
        }

        /// <summary>
        /// "Code  Name" for a course, or "(unknown course)".
        /// </summary>
        public static string CourseText(AdviserCourse course)
        {
            return course == null ? "(unknown course)" : course.Code + "  " + course.Name;
        }
    }
}
