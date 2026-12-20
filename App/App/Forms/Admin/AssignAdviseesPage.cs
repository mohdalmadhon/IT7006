using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Admin
{
    /// <summary>
    /// Lets the administrator assign advisees to an adviser.
    /// </summary>
    public class AssignAdviseesPage : DashboardPage
    {
        private readonly HashSet<string> selected = new HashSet<string>();
        private List<StudentModel> students = new List<StudentModel>();
        private List<AdviserModel> advisers = new List<AdviserModel>();
        private Dictionary<Guid, string> tracks = new Dictionary<Guid, string>();
        private BrutalTextBox searchBox;
        private BrutalComboBox trackBox;
        private BrutalComboBox adviserBox;
        private DataGridView grid;
        private Label selectedLabel;
        private Label loadLabel;
        private Label afterLabel;
        private AlertBox messageBox;

        /// <summary>
        /// Builds the page and loads students and advisers.
        /// </summary>
        public AssignAdviseesPage()
        {
            Reload();
            Build();
        }

        /// <summary>
        /// Reloads students and advisers from the database.
        /// </summary>
        private void Reload()
        {
            List<User> users = new UserRepository().GetAll();
            students = users.OfType<StudentModel>().ToList();
            advisers = users.OfType<AdviserModel>().ToList();
            tracks = new SpecializationRepository().GetAll().ToDictionary(s => s.Id, s => s.Name);
            selected.RemoveWhere(id => !students.Any(s => s.StudentId == id && string.IsNullOrEmpty(s.AdviserId)));
        }

        /// <summary>
        /// Builds the page layout.
        /// </summary>
        private void Build()
        {
            searchBox = SearchBox("Search students");
            trackBox = new BrutalComboBox();
            List<ListOption> trackOptions = new List<ListOption> { new ListOption("All tracks", null) };
            trackOptions.AddRange(tracks.OrderBy(t => t.Value).Select(t => new ListOption(t.Value, t.Key)));
            trackBox.SetOptions(trackOptions);

            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(searchBox, 400);
            toolbar.AddLeft(trackBox, 260);
            AddToolbar(toolbar);

            grid = GridStyle.Create(" ", "Student ID", "Name", "Track");
            grid.RowTemplate.Height = 46;
            GridStyle.UseMonoFont(grid, 1);
            grid.Columns[2].FillWeight = 140;
            GridStyle.UseCheckBoxes(grid, 0,
                row => Tagged(row) != null && selected.Contains(Tagged(row).StudentId),
                null,
                row =>
                {
                    StudentModel student = Tagged(row);
                    if (student != null && !selected.Remove(student.StudentId))
                    {
                        selected.Add(student.StudentId);
                    }
                    UpdateSummary();
                });
            GridStyle.ShowWhenEmpty(grid, () => students.Any(s => string.IsNullOrEmpty(s.AdviserId))
                ? "No students match your search"
                : "Every student has an adviser");

            AddColumns(62f, Card("Students without an adviser", grid), BuildAssignCard());

            searchBox.TextChanged += (sender, e) => Refill();
            trackBox.SelectedIndexChanged += (sender, e) => Refill();
            Refill();
        }

        /// <summary>
        /// Builds the card with the adviser picker and the assign button.
        /// </summary>
        private Control BuildAssignCard()
        {
            Panel body = new Panel { BackColor = Theme.Surface };

            Label caption = new Label
            {
                Text = "ADVISER",
                Dock = DockStyle.Top,
                Height = 24,
                Font = Theme.Mono(8f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.BottomLeft
            };
            adviserBox = new BrutalComboBox { Dock = DockStyle.Top, Height = 52 };
            List<ListOption> options = new List<ListOption> { new ListOption("Select an adviser", null) };
            options.AddRange(advisers.Select(a => new ListOption(a.GetFullName() + " (" + a.AdviserId + ")", a)));
            adviserBox.SetOptions(options);
            adviserBox.SelectedIndexChanged += (sender, e) => UpdateSummary();

            InfoList info = new InfoList { Dock = DockStyle.Top };
            selectedLabel = info.AddRow("Selected", "0 students");
            loadLabel = info.AddRow("Current load", "-");
            afterLabel = info.AddRow("After", "-");

            Panel buttons = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Surface };
            BrutalButton assign = new BrutalButton
            {
                Text = "ASSIGN SELECTED  →",
                Font = Theme.Mono(9f, FontStyle.Bold),
                Bounds = new Rectangle(0, 12, 220, 48),
                BackColor = Theme.Surface
            };
            assign.Click += (sender, e) => BeginInvoke((Action)Assign);
            buttons.Controls.Add(assign);

            messageBox = Alert(AlertKind.Info, string.Empty, string.Empty);
            messageBox.Height = 80;
            messageBox.Visible = false;

            body.Controls.Add(messageBox);
            body.Controls.Add(Spacer(14));
            body.Controls.Add(buttons);
            body.Controls.Add(info);
            body.Controls.Add(Spacer(14));
            body.Controls.Add(adviserBox);
            body.Controls.Add(caption);
            return Card("Assign to", body);
        }

        /// <summary>
        /// Refills the student grid using the current search and filter.
        /// </summary>
        private void Refill()
        {
            object track = trackBox.SelectedValue;
            grid.Rows.Clear();
            foreach (StudentModel student in students.Where(s =>
                string.IsNullOrEmpty(s.AdviserId)
                && (track == null || Equals(s.SpecializationId, track))
                && Matches(searchBox.Text, s.StudentId, s.GetFullName())))
            {
                string name;
                int index = grid.Rows.Add(null, student.StudentId, student.GetFullName(),
                    tracks.TryGetValue(student.SpecializationId, out name) ? name : "-");
                grid.Rows[index].Tag = student;
            }
            UpdateSummary();
        }

        /// <summary>
        /// Updates the text showing how many students are selected.
        /// </summary>
        private void UpdateSummary()
        {
            selectedLabel.Text = selected.Count + (selected.Count == 1 ? " student" : " students");
            AdviserModel adviser = adviserBox.SelectedValue as AdviserModel;
            if (adviser == null)
            {
                loadLabel.Text = "-";
                afterLabel.Text = "-";
            }
            else
            {
                int load = students.Count(s => s.AdviserId == adviser.AdviserId);
                loadLabel.Text = load + (load == 1 ? " advisee" : " advisees");
                afterLabel.Text = (load + selected.Count) + (load + selected.Count == 1 ? " advisee" : " advisees");
            }
            messageBox.Visible = false;
        }

        /// <summary>
        /// Shows a message above the grid.
        /// </summary>
        private void ShowMessage(AlertKind kind, string title, string details)
        {
            messageBox.Kind = kind;
            messageBox.Title = title;
            messageBox.Details = details;
            messageBox.Visible = true;
        }

        /// <summary>
        /// Assigns the ticked students to the chosen adviser.
        /// </summary>
        private void Assign()
        {
            AdviserModel adviser = adviserBox.SelectedValue as AdviserModel;
            if (adviser == null)
            {
                adviserBox.State = FieldState.Error;
                ShowMessage(AlertKind.Error, "No adviser selected", "Choose the adviser these students should be assigned to.");
                return;
            }
            if (selected.Count == 0)
            {
                ShowMessage(AlertKind.Error, "No students selected", "Tick at least one student in the list.");
                return;
            }

            int count = selected.Count;
            if (!TryRun("Assign advisees", () => new UserRepository().AssignAdviser(selected, adviser.AdviserId)))
            {
                return;
            }

            selected.Clear();
            TryRun("Reload students", Reload);
            Refill();
            Toast("Advisees assigned",
                count + (count == 1 ? " student was" : " students were") + " assigned to " + adviser.GetFullName() + ".");
        }

        /// <summary>
        /// Returns the student stored in a grid row.
        /// </summary>
        private static StudentModel Tagged(DataGridViewRow row)
        {
            return GridStyle.TagOf<StudentModel>(row);
        }
    }
}
