using System;
using System.Collections.Generic;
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
    /// Progression Report (screen 14) for a chosen advisee: overall progress, completed
    /// courses and remaining requirements.
    /// </summary>
    public class ProgressionReportPage : UserControl
    {
        private readonly Dictionary<Guid, string> tracks;
        private readonly List<AdviserCourse> courses;
        private readonly List<AdviserSemester> semesters;
        private readonly Dictionary<Guid, HashSet<Guid>> offerings;
        private readonly ILookup<string, AdviseeRecordEntry> records;
        private readonly ComboBox studentBox = AdviserUi.DropDown(380);
        private readonly Panel reportArea = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background };

        public ProgressionReportPage(AdviserModel adviser)
        {
            BackColor = Theme.Background;

            AdviserDataRepository data = new AdviserDataRepository();
            List<StudentModel> advisees = data.GetAdvisees(adviser.AdviserId);
            tracks = data.GetTrackNames();
            courses = data.GetCourses();
            semesters = data.GetSemesters();
            offerings = data.GetOfferings();
            records = data.GetRecordsByStudent(adviser.AdviserId);

            if (advisees.Count == 0)
            {
                Controls.Add(AdviserUi.Card("Progression report", AdviserUi.Message(AlertKind.Info, "No advisees yet",
                    "Progression reports appear once the administrator assigns students to you.")));
                studentBox.Dispose();
                return;
            }

            foreach (StudentModel student in advisees)
            {
                studentBox.Items.Add(new ListItem(student.GetFullName() + " (" + student.StudentId + ")", student));
            }
            studentBox.SelectedIndex = 0;
            studentBox.Margin = new Padding(0, 10, 0, 0);

            FlowLayoutPanel toolbar = AdviserUi.Toolbar(52);
            toolbar.Controls.Add(AdviserUi.ToolbarLabel("STUDENT", 16));
            toolbar.Controls.Add(studentBox);

            Controls.Add(reportArea);
            Controls.Add(toolbar);

            studentBox.SelectedIndexChanged += (sender, e) => ShowReport();
            ShowReport();
        }

        private void ShowReport()
        {
            AdviserUi.ClearControls(reportArea);

            StudentModel student = (StudentModel)((ListItem)studentBox.SelectedItem).Value;
            string track;
            if (!tracks.TryGetValue(student.SpecializationId, out track))
            {
                track = "-";
            }
            ProgressionReport report = ProgressionReport.Build(student, track, courses,
                records[(student.StudentId ?? string.Empty).Trim()], semesters, offerings, DateTime.Today);

            Panel summary = AdviserUi.Surface();
            List<string> lines = report.SummaryLines();
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                summary.Controls.Add(AdviserUi.Text(lines[i], 26));
            }
            summary.Controls.Add(new Label
            {
                Text = report.Percent + "% complete",
                Dock = DockStyle.Top,
                Height = 44,
                Font = Theme.Heading(20f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface
            });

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
