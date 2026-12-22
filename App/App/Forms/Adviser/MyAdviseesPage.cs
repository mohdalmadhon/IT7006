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
    /// My Advisees (screen 11): the adviser's students, and for each one their
    /// specialization and academic history.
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
            BackColor = Theme.Background;

            AdviserDataRepository data = new AdviserDataRepository();
            advisees = data.GetAdvisees(adviser.AdviserId);
            tracks = data.GetTrackNames();
            courseById = data.GetCourses().ToDictionary(c => c.Id);
            semesterById = data.GetSemesters().ToDictionary(s => s.Id);
            records = data.GetRecordsByStudent(adviser.AdviserId);

            ShowList();
        }

        private void ShowList()
        {
            AdviserUi.ClearControls(this);

            if (advisees.Count == 0)
            {
                Controls.Add(AdviserUi.Card("Advisees", AdviserUi.Message(AlertKind.Info, "No advisees yet",
                    "Students appear here once the administrator assigns them to you.")));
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
                    OpenHistory(grid.Rows[e.RowIndex].Tag as StudentModel);
                }
            };

            BrutalButton view = AdviserUi.PrimaryButton("VIEW HISTORY", 190);
            view.Location = new Point(0, 4);
            view.Click += (sender, e) =>
            {
                if (grid.CurrentRow != null)
                {
                    OpenHistory(grid.CurrentRow.Tag as StudentModel);
                }
            };
            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Theme.Surface };
            toolbar.Controls.Add(view);
            Label hint = AdviserUi.Text("Select a student and choose View history, or double-click a row.", 28);
            hint.ForeColor = Theme.Sub;

            Panel body = AdviserUi.Surface();
            body.Controls.Add(grid);
            body.Controls.Add(toolbar);
            body.Controls.Add(hint);
            Controls.Add(AdviserUi.Card("Advisees (" + advisees.Count + ")", body));
        }

        // switching views disposes the grid and button that raised the event, so it waits until the event is done
        private void OpenHistory(StudentModel student)
        {
            if (student != null)
            {
                BeginInvoke((Action)(() => ShowHistory(student)));
            }
        }

        private void ShowHistory(StudentModel student)
        {
            AdviserUi.ClearControls(this);

            List<AdviseeRecordEntry> record = records[(student.StudentId ?? string.Empty).Trim()]
                .OrderBy(r => SemesterStart(r.SemesterId))
                .ThenBy(r => courseById.ContainsKey(r.CourseId) ? courseById[r.CourseId].Code : string.Empty, StringComparer.OrdinalIgnoreCase)
                .ToList();

            Control history;
            if (record.Count == 0)
            {
                history = AdviserUi.Message(AlertKind.Info, "No academic record yet", "This student has no enrollments stored.");
            }
            else
            {
                DataGridView grid = AdviserUi.CreateGrid("Semester", "Code", "Course", "Grade", "Status");
                foreach (AdviseeRecordEntry entry in record)
                {
                    AdviserCourse course;
                    courseById.TryGetValue(entry.CourseId, out course);
                    AdviserSemester semester;
                    semesterById.TryGetValue(entry.SemesterId, out semester);
                    grid.Rows.Add(
                        semester == null ? "-" : semester.Name,
                        course == null ? "?" : course.Code,
                        course == null ? "(unknown course)" : course.Name,
                        string.IsNullOrEmpty(entry.Grade) ? "-" : entry.Grade,
                        AdviserUi.RecordStatusText(entry.Status));
                }
                history = grid;
            }

            Panel details = AdviserUi.Surface();
            details.Controls.Add(DetailLine("Email", student.Email));
            details.Controls.Add(DetailLine("Specialization", TrackOf(student)));
            details.Controls.Add(DetailLine("Student ID", student.StudentId));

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
            columns.Controls.Add(AdviserUi.Card(student.GetFullName(), details), 0, 0);
            columns.Controls.Add(AdviserUi.Card("Academic history", history), 1, 0);

            BrutalButton back = AdviserUi.SecondaryButton("BACK TO ADVISEES", 230);
            back.BackColor = Theme.Background;
            back.Click += (sender, e) => BeginInvoke((Action)ShowList);
            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Background };
            toolbar.Controls.Add(back);

            Controls.Add(columns);
            Controls.Add(toolbar);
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

        // a small caption with the value underneath
        private static Control DetailLine(string caption, string value)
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
