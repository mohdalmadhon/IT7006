using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;

namespace App.Forms.Admin
{
    /// <summary>
    /// Lets the administrator choose which courses are offered in each semester.
    /// </summary>
    public class CourseOfferingsPage : DashboardPage
    {
        private readonly HashSet<Guid> selected = new HashSet<Guid>();
        private List<Semester> semesters = new List<Semester>();
        private List<Course> courses = new List<Course>();
        private Semester semester;
        private bool dirty;
        private BrutalComboBox semesterBox;
        private BrutalTextBox datesBox;
        private DataGridView grid;
        private Label countLabel;
        private AlertBox messageBox;

        /// <summary>
        /// Builds the page and loads the semesters.
        /// </summary>
        public CourseOfferingsPage()
        {
            semesters = new SemesterRepository().GetAll();
            courses = new CourseRepository().GetAll();
            semester = semesters.FirstOrDefault(s => s.StartDate.Date > DateTime.Today) ?? semesters.LastOrDefault();
            Build();
        }

        /// <summary>
        /// Builds the page for the selected semester.
        /// </summary>
        private void Build()
        {
            ClearRows();

            semesterBox = new BrutalComboBox();
            semesterBox.SetOptions(semesters.Select(s => new ListOption(s.Name + "  (" + s.Year + " / " + s.SemesterNumber + ")", s)));
            if (semester != null)
            {
                semesterBox.SelectValue(semester);
            }
            datesBox = new BrutalTextBox { Enabled = false };

            BrutalButton saveButton = PrimaryButton("SAVE OFFERINGS");
            saveButton.Click += (sender, e) => BeginInvoke((Action)SaveOfferings);
            BrutalButton newButton = SecondaryButton("+  NEW SEMESTER");
            newButton.Click += (sender, e) => BeginInvoke((Action)NewSemester);

            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(semesterBox, 300);
            toolbar.AddLeft(datesBox, 250);
            toolbar.AddRight(saveButton, 0);
            toolbar.AddRight(newButton, 0);
            AddToolbar(toolbar);

            Panel body = new Panel { BackColor = Theme.Surface };
            Panel header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Theme.Surface };
            countLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = Theme.Mono(8f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.MiddleLeft
            };
            BrutalButton selectAll = new BrutalButton
            {
                Text = "SELECT ALL",
                FillColor = Theme.Surface,
                TextColor = Theme.Main,
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ShadowOffset = 3,
                Dock = DockStyle.Right,
                Width = 130,
                BackColor = Theme.Surface
            };
            selectAll.Click += (sender, e) =>
            {
                if (selected.Count == courses.Count)
                {
                    selected.Clear();
                }
                else
                {
                    foreach (Course course in courses)
                    {
                        selected.Add(course.Id);
                    }
                }
                dirty = true;
                grid.Invalidate();
                UpdateCount();
            };
            header.Controls.Add(countLabel);
            header.Controls.Add(selectAll);

            messageBox = Alert(AlertKind.Info, string.Empty, string.Empty);
            messageBox.Visible = false;

            grid = GridStyle.Create(" ", "Code", "Course", "Specialization");
            grid.RowTemplate.Height = 44;
            GridStyle.UseMonoFont(grid, 1);
            GridStyle.UsePills(grid, 3);
            grid.Columns[1].FillWeight = 55;
            grid.Columns[2].FillWeight = 170;
            grid.Columns[3].FillWeight = 80;
            GridStyle.UseCheckBoxes(grid, 0,
                row => Tagged(row) != null && selected.Contains(Tagged(row).Id),
                row => semester != null,
                row =>
                {
                    Course course = Tagged(row);
                    if (course != null && !selected.Remove(course.Id))
                    {
                        selected.Add(course.Id);
                    }
                    dirty = true;
                    UpdateCount();
                });
            GridStyle.ShowWhenEmpty(grid, () => "The catalog is empty. Add courses first.");
            foreach (Course course in courses)
            {
                int index = grid.Rows.Add(null, course.Code, course.Name,
                    course.IsCore() || course.Specialization == null ? "CORE" : course.Specialization.Name);
                grid.Rows[index].Tag = course;
            }

            body.Controls.Add(grid);
            body.Controls.Add(Spacer(8));
            body.Controls.Add(messageBox);
            body.Controls.Add(header);
            AddFill(Card(null, body));

            semesterBox.SelectedIndexChanged += (sender, e) =>
            {
                Semester chosen = semesterBox.SelectedValue as Semester;
                if (chosen == null || chosen == semester)
                {
                    return;
                }
                if (dirty && MessageBox.Show(FindForm(), "You have unsaved changes for " + semester.Name + ". Discard them?",
                    "SCAIS - Course offerings", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    BeginInvoke((Action)(() => semesterBox.SelectValue(semester)));
                    return;
                }
                semester = chosen;
                TryRun("Load offerings", LoadOfferings);
            };
            TryRun("Load offerings", LoadOfferings);
        }

        /// <summary>
        /// Ticks the courses already offered in the selected semester.
        /// </summary>
        private void LoadOfferings()
        {
            selected.Clear();
            dirty = false;
            messageBox.Visible = false;
            if (semester == null)
            {
                datesBox.Text = string.Empty;
                ShowMessage(AlertKind.Warning, "No semester yet", "Create a semester first, then choose the courses it offers.");
                UpdateCount();
                grid.Invalidate();
                return;
            }

            foreach (Course course in new CourseRepository().GetOfferedCourses(semester))
            {
                selected.Add(course.Id);
            }
            datesBox.Text = semester.StartDate.ToString("d MMM") + " – " + semester.EndDate.ToString("d MMM yyyy");
            if (semester.EndDate.Date < DateTime.Today)
            {
                ShowMessage(AlertKind.Warning, semester.Name + " has ended", "Changing its offerings won't affect any plans.");
            }
            grid.Invalidate();
            UpdateCount();
        }

        /// <summary>
        /// Updates the number of courses ticked.
        /// </summary>
        private void UpdateCount()
        {
            countLabel.Text = selected.Count + " OF " + courses.Count + " COURSES SELECTED";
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
        /// Saves the ticked courses as the offerings for the selected semester.
        /// </summary>
        private void SaveOfferings()
        {
            if (semester == null)
            {
                ShowMessage(AlertKind.Error, "No semester selected", "Create a semester first with + NEW SEMESTER.");
                return;
            }

            List<Course> offered = courses.Where(c => selected.Contains(c.Id)).ToList();
            if (TryRun("Save offerings", () => new CourseRepository().ReplaceOfferings(semester, offered)))
            {
                dirty = false;
                messageBox.Visible = false;
                Toast("Offerings saved",
                    offered.Count + (offered.Count == 1 ? " course is" : " courses are") + " offered in " + semester.Name + ".");
            }
        }

        /// <summary>
        /// Opens the dialog to add a new semester.
        /// </summary>
        private void NewSemester()
        {
            using (NewSemesterDialog dialog = new NewSemesterDialog(semesters))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK || dialog.CreatedSemester == null)
                {
                    return;
                }
                Semester created = dialog.CreatedSemester;
                TryRun("Reload semesters", () => semesters = new SemesterRepository().GetAll());
                semester = semesters.FirstOrDefault(s => s.Id == created.Id) ?? created;
                Build();
                Toast(semester.Name + " created", "Now tick the courses it offers and save.");
            }
        }

        /// <summary>
        /// Returns the course stored in a grid row.
        /// </summary>
        private static Course Tagged(DataGridViewRow row)
        {
            return GridStyle.TagOf<Course>(row);
        }
    }
}
