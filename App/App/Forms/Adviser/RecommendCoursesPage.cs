using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Helpers;
using App.Models;
using App.Services;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Task 12: for a chosen advisee and upcoming semester, lists the offered courses the
    /// student can take (recommended) and the ones they can't take yet, with the reason.
    /// Only courses offered that semester (course_offerings), in the student's curriculum,
    /// and not already completed or being taken are considered.
    /// </summary>
    public class RecommendCoursesPage : UserControl
    {
        private readonly List<StudentModel> advisees;
        private readonly Dictionary<Guid, string> tracks;
        private readonly List<AdviserCourse> courses;
        private readonly Dictionary<Guid, HashSet<Guid>> offerings;
        private readonly ILookup<string, AdviseeRecordEntry> records;
        private readonly ComboBox studentBox = AdviserUi.DropDown(380);
        private readonly ComboBox semesterBox = AdviserUi.DropDown(240);
        private readonly DataGridView eligibleGrid = AdviserUi.CreateGrid("Code", "Course", "Type");
        private readonly DataGridView blockedGrid = AdviserUi.CreateGrid("Code", "Course", "Not met yet");
        private readonly Label eligibleTitle = new Label();
        private readonly Label blockedTitle = new Label();

        public RecommendCoursesPage(AdviserModel adviser)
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
            offerings = data.GetOfferings();
            records = data.GetRecordsForAdviser(adviser.AdviserId)
                .ToLookup(r => r.StudentId.Trim(), StringComparer.OrdinalIgnoreCase);
            List<AdviserSemester> upcoming = data.GetSemesters()
                .Where(s => s.StartDate.Date > DateTime.Today)
                .OrderBy(s => s.StartDate)
                .ToList();

            if (advisees.Count == 0 || upcoming.Count == 0)
            {
                Panel empty = AdviserUi.Surface();
                empty.Controls.Add(advisees.Count == 0
                    ? AdviserUi.Alert(AlertKind.Info, "No advisees yet",
                        "Recommendations appear once the administrator assigns students to you.")
                    : AdviserUi.Alert(AlertKind.Info, "No upcoming semester",
                        "There is no semester starting after today, so there is nothing to recommend for yet."));
                Controls.Add(AdviserUi.Card("Recommend courses", empty));
                eligibleGrid.Dispose();
                blockedGrid.Dispose();
                return;
            }

            foreach (StudentModel student in advisees)
            {
                studentBox.Items.Add(new ListItem(student.GetFullName() + " (" + student.StudentId + ")", student));
            }
            foreach (AdviserSemester semester in upcoming)
            {
                semesterBox.Items.Add(new ListItem(semester.Name + "  (starts " + semester.StartDate.ToString("d MMM yyyy") + ")", semester));
            }
            studentBox.SelectedIndex = 0;
            semesterBox.SelectedIndex = 0;

            // Toolbar with the two selections.
            FlowLayoutPanel toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 64,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Theme.Background
            };
            toolbar.Controls.Add(ToolbarLabel("STUDENT"));
            toolbar.Controls.Add(studentBox);
            toolbar.Controls.Add(ToolbarLabel("SEMESTER"));
            toolbar.Controls.Add(semesterBox);
            studentBox.Margin = new Padding(0, 14, 24, 0);
            semesterBox.Margin = new Padding(0, 14, 0, 0);

            TableLayoutPanel columns = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Theme.Background
            };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
            columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            columns.Controls.Add(GridCard(eligibleTitle, eligibleGrid), 0, 0);
            columns.Controls.Add(GridCard(blockedTitle, blockedGrid), 1, 0);

            // Docked controls are laid out in reverse order of adding: fill first, then the toolbar.
            Controls.Add(columns);
            Controls.Add(toolbar);

            studentBox.SelectedIndexChanged += (sender, e) => Refill();
            semesterBox.SelectedIndexChanged += (sender, e) => Refill();
            Refill();
        }

        /// <summary>
        /// Recalculates both lists for the selected student and semester.
        /// </summary>
        private void Refill()
        {
            eligibleGrid.Rows.Clear();
            blockedGrid.Rows.Clear();

            ListItem studentItem = studentBox.SelectedItem as ListItem;
            ListItem semesterItem = semesterBox.SelectedItem as ListItem;
            StudentModel student = studentItem == null ? null : studentItem.Value as StudentModel;
            AdviserSemester semester = semesterItem == null ? null : semesterItem.Value as AdviserSemester;
            if (student == null || semester == null)
            {
                return;
            }

            List<AdviseeRecordEntry> record = records[(student.StudentId ?? string.Empty).Trim()].ToList();
            AdviserEligibility eligibility = new AdviserEligibility(courses, record);
            HashSet<Guid> offered;
            if (!offerings.TryGetValue(semester.Id, out offered))
            {
                offered = new HashSet<Guid>();
            }

            // Courses offered together this semester can satisfy each other's corequisites.
            List<AdviserCourse> choices = eligibility.Choices(offered, student.SpecializationId);
            HashSet<Guid> together = new HashSet<Guid>(choices.Select(c => c.Id));

            int eligibleCount = 0;
            int blockedCount = 0;
            foreach (AdviserCourse course in choices)
            {
                AdviserCourseCheck check = eligibility.Check(course, together);
                if (check.IsEligible)
                {
                    eligibleGrid.Rows.Add(course.Code, course.Name, course.IsCommon ? "Common" : "Track");
                    eligibleCount++;
                }
                else
                {
                    blockedGrid.Rows.Add(course.Code, course.Name, string.Join("; ", check.Unmet.Select(Missing)));
                    blockedCount++;
                }
            }

            string track;
            if (!tracks.TryGetValue(student.SpecializationId, out track))
            {
                track = "-";
            }
            eligibleTitle.Text = "Recommended for " + semester.Name + " (" + eligibleCount + ")";
            blockedTitle.Text = "Not yet eligible (" + blockedCount + ")";
            if (offered.Count == 0)
            {
                eligibleTitle.Text = "No courses are offered in " + semester.Name + " yet";
            }
            else if (choices.Count == 0)
            {
                eligibleTitle.Text = "Nothing left to take in " + semester.Name + " for the " + track + " track";
            }
        }

        /// <summary>
        /// Text for one requisite that isn't met.
        /// </summary>
        private static string Missing(AdviserRequisiteCheck check)
        {
            string code = check.RequiredCourse == null ? "(unknown course)" : check.RequiredCourse.Code;
            return check.Type == RequisiteType.Prerequisite
                ? "Prerequisite " + code + " (" + AdviserEligibility.StateText(check.State) + ")"
                : "Corequisite " + code + " (" + AdviserEligibility.StateText(check.State) + ")";
        }

        private static Label ToolbarLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Margin = new Padding(0, 20, 8, 0),
                Font = Theme.Mono(8.5f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Background
            };
        }

        /// <summary>
        /// A card whose title label can change, holding one grid.
        /// </summary>
        private static BrutalPanel GridCard(Label title, DataGridView grid)
        {
            title.Dock = DockStyle.Top;
            title.Height = 36;
            title.Font = Theme.Heading(13f);
            title.ForeColor = Theme.Main;
            title.BackColor = Theme.Surface;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.AutoEllipsis = true;
            Panel body = AdviserUi.Surface();
            // Docked controls are laid out in reverse order of adding: fill first, then the title.
            body.Controls.Add(grid);
            body.Controls.Add(title);
            return AdviserUi.Card(null, body);
        }
    }
}
