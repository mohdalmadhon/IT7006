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
    /// Advisee Plan Status Report (screen 15) for a chosen semester.
    /// </summary>
    public class PlanStatusReportPage : UserControl
    {
        private readonly List<StudentModel> advisees;
        private readonly Dictionary<Guid, string> tracks;
        private readonly List<AdviserCourse> courses;
        private readonly List<CoursePlan> plans;
        private readonly ComboBox semesterBox = AdviserUi.DropDown(300);
        private readonly Panel reportArea = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background };

        public PlanStatusReportPage(AdviserModel adviser)
        {
            BackColor = Theme.Background;

            AdviserDataRepository data = new AdviserDataRepository();
            advisees = data.GetAdvisees(adviser.AdviserId);
            tracks = data.GetTrackNames();
            courses = data.GetCourses();
            plans = new CoursePlanRepository().GetByAdviser(adviser.AdviserId);
            List<AdviserSemester> semesters = data.GetSemesters().OrderByDescending(s => s.StartDate).ToList();

            if (semesters.Count == 0)
            {
                Controls.Add(AdviserUi.Card("Advisee plan status", AdviserUi.Message(AlertKind.Info, "No semesters yet",
                    "The plan status report needs at least one semester.")));
                semesterBox.Dispose();
                return;
            }

            foreach (AdviserSemester semester in semesters)
            {
                semesterBox.Items.Add(new ListItem(semester.Name + "  (starts " + semester.StartDate.ToString("d MMM yyyy") + ")", semester));
            }
            // start on the next semester to plan for, or the latest one if none is coming up
            AdviserSemester next = semesters.Where(s => s.StartDate.Date > DateTime.Today).OrderBy(s => s.StartDate).FirstOrDefault();
            semesterBox.SelectedIndex = next == null ? 0 : semesters.IndexOf(next);
            semesterBox.Margin = new Padding(0, 10, 0, 0);

            FlowLayoutPanel toolbar = AdviserUi.Toolbar(52);
            toolbar.Controls.Add(AdviserUi.ToolbarLabel("SEMESTER", 16));
            toolbar.Controls.Add(semesterBox);

            Controls.Add(reportArea);
            Controls.Add(toolbar);

            semesterBox.SelectedIndexChanged += (sender, e) => ShowReport();
            ShowReport();
        }

        private void ShowReport()
        {
            AdviserUi.ClearControls(reportArea);

            AdviserSemester semester = (AdviserSemester)((ListItem)semesterBox.SelectedItem).Value;
            PlanStatusReport report = PlanStatusReport.Build(semester, advisees, tracks, plans, courses);

            Control table;
            if (report.Rows.Count == 0)
            {
                table = AdviserUi.Message(AlertKind.Info, "No advisees yet",
                    "The report lists your advisees once the administrator assigns students to you.");
            }
            else
            {
                DataGridView grid = AdviserUi.CreateGrid("Student", "Student ID", "Track", "Status", "Courses", "Submitted", "Adviser remarks");
                foreach (PlanStatusRow row in report.Rows)
                {
                    grid.Rows.Add(
                        row.Student.GetFullName(),
                        row.Student.StudentId,
                        row.TrackName,
                        row.StatusText,
                        row.CourseCodes,
                        row.Plan == null ? "-" : row.Plan.SubmittedAt.ToString("d MMM yyyy"),
                        row.Plan == null || string.IsNullOrWhiteSpace(row.Plan.AdviserRemarks) ? "-" : row.Plan.AdviserRemarks);
                }
                table = grid;
            }

            Panel body = AdviserUi.Surface();
            body.Controls.Add(table);
            body.Controls.Add(AdviserUi.Spacer(8));
            List<string> lines = report.SummaryLines();
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                body.Controls.Add(AdviserUi.Text(lines[i], 26));
            }
            reportArea.Controls.Add(AdviserUi.Card("Advisee plan status · " + semester.Name, body));
        }
    }
}
