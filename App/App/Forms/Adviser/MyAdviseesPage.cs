using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Helpers;
using App.Models;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Task 11: the list of the adviser's students and, for each one, their specialization
    /// and academic history.
    /// </summary>
    public class MyAdviseesPage : UserControl
    {
        private readonly List<StudentModel> advisees;
        private readonly Dictionary<Guid, string> tracks;
        private readonly Dictionary<Guid, AdviserCourse> courseById;
        private readonly Dictionary<Guid, AdviserSemester> semesterById;
        private readonly ILookup<string, AdviseeRecordEntry> records;

        public MyAdviseesPage(AdviserModel adviser)
        {
            if (adviser == null)
            {
                throw new ArgumentNullException(nameof(adviser));
            }
            BackColor = Theme.Background;

            AdviserDataRepository data = new AdviserDataRepository();
            advisees = data.GetAdvisees(adviser.AdviserId);
            tracks = data.GetTrackNames();
            courseById = data.GetCourses().ToDictionary(c => c.Id);
            semesterById = data.GetSemesters().ToDictionary(s => s.Id);
            records = data.GetRecordsForAdviser(adviser.AdviserId)
                .ToLookup(r => r.StudentId.Trim(), StringComparer.OrdinalIgnoreCase);

            ShowList();
        }

        /// <summary>
        /// Shows every advisee with their track.
        /// </summary>
        private void ShowList()
        {
            ClearPage();

            if (advisees.Count == 0)
            {
                Panel empty = AdviserUi.Surface();
                empty.Controls.Add(AdviserUi.Alert(AlertKind.Info, "No advisees yet",
                    "Students appear here once the administrator assigns them to you."));
                Controls.Add(AdviserUi.Card("Advisees", empty));
                return;
            }

            DataGridView grid = AdviserUi.CreateGrid("Student", "Student ID", "Track", "Email");
            foreach (StudentModel student in advisees)
            {
                int index = grid.Rows.Add(student.GetFullName(), student.StudentId, TrackOf(student), student.Email);
                grid.Rows[index].Tag = student;
            }
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    StudentModel student = grid.Rows[e.RowIndex].Tag as StudentModel;
                    if (student != null)
                    {
                        BeginInvoke((Action)(() => ShowHistory(student)));
                    }
                }
            };

            BrutalButton view = AdviserUi.PrimaryButton("VIEW HISTORY", 190);
            view.Click += (sender, e) =>
            {
                StudentModel student = grid.CurrentRow == null ? null : grid.CurrentRow.Tag as StudentModel;
                if (student != null)
                {
                    BeginInvoke((Action)(() => ShowHistory(student)));
                }
            };

            Panel body = AdviserUi.Surface();
            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Theme.Surface };
            view.Location = new Point(0, 4);
            toolbar.Controls.Add(view);
            Label hint = AdviserUi.Text("Select a student and choose View history, or double-click a row.", 28);
            hint.ForeColor = Theme.Sub;

            // Docked controls are laid out in reverse order of adding: fill first, then the top rows from the bottom up.
            body.Controls.Add(grid);
            body.Controls.Add(toolbar);
            body.Controls.Add(hint);
            Controls.Add(AdviserUi.Card("Advisees (" + advisees.Count + ")", body));
        }

        /// <summary>
        /// Shows one advisee's specialization and their academic history.
        /// </summary>
        private void ShowHistory(StudentModel student)
        {
            ClearPage();

            List<AdviseeRecordEntry> record = RecordOf(student);

            DataGridView grid = AdviserUi.CreateGrid("Semester", "Code", "Course", "Grade", "Status");
            foreach (AdviseeRecordEntry entry in record
                .OrderBy(r => SemesterStart(r.SemesterId))
                .ThenBy(r => courseById.ContainsKey(r.CourseId) ? courseById[r.CourseId].Code : string.Empty, StringComparer.OrdinalIgnoreCase))
            {
                AdviserCourse course;
                courseById.TryGetValue(entry.CourseId, out course);
                AdviserSemester semester;
                semesterById.TryGetValue(entry.SemesterId, out semester);
                grid.Rows.Add(
                    semester == null ? "-" : semester.Name,
                    course == null ? "?" : course.Code,
                    course == null ? "(unknown course)" : course.Name,
                    string.IsNullOrWhiteSpace(entry.Grade) ? "-" : entry.Grade.Trim(),
                    AdviserUi.RecordStatusText(entry.Status));
            }

            BrutalButton back = AdviserUi.SecondaryButton("←  BACK TO ADVISEES", 230);
            back.Click += (sender, e) => BeginInvoke((Action)ShowList);
            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Background };
            back.BackColor = Theme.Background;
            back.Location = new Point(0, 0);
            toolbar.Controls.Add(back);

            Panel summary = AdviserUi.Surface();
            // Docked controls are laid out in reverse order of adding: add from the bottom up.
            summary.Controls.Add(SummaryLine("Email", student.Email));
            summary.Controls.Add(SummaryLine("Specialization", TrackOf(student)));
            summary.Controls.Add(SummaryLine("Student ID", student.StudentId));

            Control historyBody;
            if (record.Count == 0)
            {
                Panel empty = AdviserUi.Surface();
                empty.Controls.Add(AdviserUi.Alert(AlertKind.Info, "No academic record yet",
                    "This student has no enrollments stored."));
                grid.Dispose();
                historyBody = empty;
            }
            else
            {
                historyBody = grid;
            }

            TableLayoutPanel columns = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Theme.Background
            };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66f));
            columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            columns.Controls.Add(AdviserUi.Card(student.GetFullName(), summary), 0, 0);
            columns.Controls.Add(AdviserUi.Card("Academic history", historyBody), 1, 0);

            // Docked controls are laid out in reverse order of adding: fill first, then the toolbar.
            Controls.Add(columns);
            Controls.Add(toolbar);
        }

        private List<AdviseeRecordEntry> RecordOf(StudentModel student)
        {
            return records[(student.StudentId ?? string.Empty).Trim()].ToList();
        }

        private string TrackOf(StudentModel student)
        {
            string track;
            return tracks.TryGetValue(student.SpecializationId, out track) ? track : "-";
        }

        private DateTime SemesterStart(Guid semesterId)
        {
            AdviserSemester semester;
            return semesterById.TryGetValue(semesterId, out semester) ? semester.StartDate : DateTime.MinValue;
        }

        /// <summary>
        /// Removes and disposes the current view.
        /// </summary>
        private void ClearPage()
        {
            List<Control> old = Controls.Cast<Control>().ToList();
            Controls.Clear();
            foreach (Control control in old)
            {
                control.Dispose();
            }
        }

        private static Control SummaryLine(string caption, string value)
        {
            Panel line = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Theme.Surface };
            line.Controls.Add(new Label
            {
                Text = string.IsNullOrEmpty(value) ? "-" : value,
                Dock = DockStyle.Fill,
                Font = Theme.Sans(10.5f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface,
                AutoEllipsis = true
            });
            line.Controls.Add(new Label
            {
                Text = caption.ToUpperInvariant(),
                Dock = DockStyle.Top,
                Height = 20,
                Font = Theme.Mono(8f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface
            });
            return line;
        }
    }
}
