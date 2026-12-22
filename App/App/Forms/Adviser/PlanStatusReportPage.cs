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
    /// Task 15: shows, for a chosen semester, which advisees submitted a plan and whether it is
    /// waiting for review, approved or declined, and which advisees have no plan.
    /// </summary>
    public class PlanStatusReportPage : UserControl
    {
        private readonly List<StudentModel> advisees;
        private readonly Dictionary<Guid, string> tracks;
        private readonly List<AdviserCourse> courses;
        private readonly List<CoursePlan> plans;
        private readonly ComboBox semesterBox = AdviserUi.DropDown(300);
        private readonly Panel reportArea = new Panel();

        public PlanStatusReportPage(AdviserModel adviser)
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
            plans = data.GetPlansFor(advisees);
            List<AdviserSemester> semesters = data.GetSemesters().OrderByDescending(s => s.StartDate).ToList();

            if (semesters.Count == 0)
            {
                Panel empty = AdviserUi.Surface();
                empty.Controls.Add(AdviserUi.Alert(AlertKind.Info, "No semesters yet",
                    "The plan status report needs at least one semester."));
                Controls.Add(AdviserUi.Card("Advisee plan status", empty));
                return;
            }

            foreach (AdviserSemester semester in semesters)
            {
                semesterBox.Items.Add(new ListItem(semester.Name + "  (starts " + semester.StartDate.ToString("d MMM yyyy") + ")", semester));
            }
            // Start with the next semester to plan for: the earliest one starting after today, otherwise the latest.
            AdviserSemester next = semesters.Where(s => s.StartDate.Date > DateTime.Today).OrderBy(s => s.StartDate).FirstOrDefault();
            semesterBox.SelectedIndex = next == null ? 0 : semesters.IndexOf(next);
            semesterBox.Margin = new Padding(0, 10, 0, 0);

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
                Text = "SEMESTER",
                AutoSize = true,
                Margin = new Padding(0, 16, 8, 0),
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Background
            });
            toolbar.Controls.Add(semesterBox);

            reportArea.Dock = DockStyle.Fill;
            reportArea.BackColor = Theme.Background;

            // Docked controls are laid out in reverse order of adding: fill first, then the toolbar.
            Controls.Add(reportArea);
            Controls.Add(toolbar);

            semesterBox.SelectedIndexChanged += (sender, e) => Rebuild();
            Rebuild();
        }

        /// <summary>
        /// Builds and shows the report for the selected semester.
        /// </summary>
        private void Rebuild()
        {
            List<Control> old = reportArea.Controls.Cast<Control>().ToList();
            reportArea.Controls.Clear();
            foreach (Control control in old)
            {
                control.Dispose();
            }

            ListItem item = semesterBox.SelectedItem as ListItem;
            AdviserSemester semester = item == null ? null : item.Value as AdviserSemester;
            if (semester == null)
            {
                return;
            }
            PlanStatusReport report = PlanStatusReport.Build(semester, advisees, tracks, plans, courses);

            Panel body = AdviserUi.Surface();
            Control table;
            if (report.Rows.Count == 0)
            {
                Panel empty = AdviserUi.Surface();
                empty.Controls.Add(AdviserUi.Alert(AlertKind.Info, "No advisees yet",
                    "The report lists your advisees once the administrator assigns students to you."));
                table = empty;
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

            // Docked controls are laid out in reverse order of adding: fill first, then the summary lines from the bottom up.
            body.Controls.Add(table);
            body.Controls.Add(AdviserUi.Spacer(8));
            List<string> lines = report.SummaryLines();
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                body.Controls.Add(AdviserUi.Text(lines[i], 26));
            }

            BrutalPanel card = AdviserUi.Card("Advisee plan status · " + semester.Name, body);
            reportArea.Controls.Add(card);
        }
    }
}
