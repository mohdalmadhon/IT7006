using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Helpers;
using App.Models;
using App.Reports;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Task 14: shows the progression report for a chosen advisee: progress against the
    /// curriculum, completed courses and remaining requirements.
    /// </summary>
    public class ProgressionReportPage : UserControl
    {
        private readonly List<StudentModel> advisees;
        private readonly Dictionary<Guid, string> tracks;
        private readonly List<AdviserCourse> courses;
        private readonly List<AdviserSemester> semesters;
        private readonly Dictionary<Guid, HashSet<Guid>> offerings;
        private readonly ILookup<string, AdviseeRecordEntry> records;
        private readonly ComboBox studentBox = AdviserUi.DropDown(380);
        private readonly Panel reportArea = new Panel();

        public ProgressionReportPage(AdviserModel adviser)
        {
            if (adviser == null)
            {
                throw new ArgumentNullException(nameof(adviser));
            }
            BackColor = Theme.Background;

            AdviserDataRepository data = new AdviserDataRepository();
            advisees = data.GetAdvisees(adviser.AdviserId);
            tracks = data.GetTrackNames();
            courses = data.GetCourses();
            semesters = data.GetSemesters();
            offerings = data.GetOfferings();
            records = data.GetRecordsForAdviser(adviser.AdviserId)
                .ToLookup(r => r.StudentId.Trim(), StringComparer.OrdinalIgnoreCase);

            if (advisees.Count == 0)
            {
                Panel empty = AdviserUi.Surface();
                empty.Controls.Add(AdviserUi.Alert(AlertKind.Info, "No advisees yet",
                    "Progression reports appear once the administrator assigns students to you."));
                Controls.Add(AdviserUi.Card("Progression report", empty));
                return;
            }

            foreach (StudentModel student in advisees)
            {
                studentBox.Items.Add(new ListItem(student.GetFullName() + " (" + student.StudentId + ")", student));
            }
            studentBox.SelectedIndex = 0;
            studentBox.Margin = new Padding(0, 10, 0, 0);

            FlowLayoutPanel toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Theme.Background
            };
            toolbar.Controls.Add(new Label
            {
                Text = "STUDENT",
                AutoSize = true,
                Margin = new Padding(0, 16, 8, 0),
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Background
            });
            toolbar.Controls.Add(studentBox);

            reportArea.Dock = DockStyle.Fill;
            reportArea.BackColor = Theme.Background;

            // Docked controls are laid out in reverse order of adding: fill first, then the toolbar.
            Controls.Add(reportArea);
            Controls.Add(toolbar);

            studentBox.SelectedIndexChanged += (sender, e) => Rebuild();
            Rebuild();
        }

        /// <summary>
        /// Builds and shows the report for the selected student.
        /// </summary>
        private void Rebuild()
        {
            List<Control> old = reportArea.Controls.Cast<Control>().ToList();
            reportArea.Controls.Clear();
            foreach (Control control in old)
            {
                control.Dispose();
            }

            ListItem item = studentBox.SelectedItem as ListItem;
            StudentModel student = item == null ? null : item.Value as StudentModel;
            if (student == null)
            {
                return;
            }

            string track;
            if (!tracks.TryGetValue(student.SpecializationId, out track))
            {
                track = "-";
            }
            ProgressionReport report = ProgressionReport.Build(student, track, courses,
                records[(student.StudentId ?? string.Empty).Trim()], semesters, offerings, DateTime.Today);

            Panel summary = AdviserUi.Surface();
            List<string> lines = report.SummaryLines();
            // Docked controls are laid out in reverse order of adding: add from the bottom up.
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                summary.Controls.Add(AdviserUi.Text(lines[i], 26));
            }
            Label percent = new Label
            {
                Text = report.Percent + "% complete",
                Dock = DockStyle.Top,
                Height = 44,
                Font = Theme.Heading(20f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface
            };
            summary.Controls.Add(percent);

            DataGridView completed = AdviserUi.CreateGrid("Code", "Course", "Type", "Semester", "Grade");
            foreach (ProgressionCompletedRow row in report.Completed)
            {
                completed.Rows.Add(row.Course.Code, row.Course.Name, row.Type, row.SemesterName, row.Grade);
            }
            DataGridView remaining = AdviserUi.CreateGrid("Code", "Course", "Type", "Status", "Next offered");
            foreach (ProgressionRemainingRow row in report.Remaining)
            {
                remaining.Rows.Add(row.Course.Code, row.Course.Name, row.Type, row.Status, row.NextOffered);
            }

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Theme.Background
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 230f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            BrutalPanel summaryCard = AdviserUi.Card("Progress", summary);
            layout.Controls.Add(summaryCard, 0, 0);
            layout.SetColumnSpan(summaryCard, 2);
            layout.Controls.Add(AdviserUi.Card("Completed courses (" + report.Completed.Count + ")", completed), 0, 1);
            layout.Controls.Add(AdviserUi.Card("Remaining requirements (" + report.Remaining.Count + ")", remaining), 1, 1);
            reportArea.Controls.Add(layout);
        }
    }
}
