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
    /// Recommend Courses (screen 12): for an advisee and an upcoming semester, the offered courses
    /// they can take and the ones they can't take yet, with the reason. Recommendations are only
    /// shown, because the database has no table to store them.
    /// </summary>
    public class RecommendCoursesPage : UserControl
    {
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
            BackColor = Theme.Background;

            AdviserDataRepository data = new AdviserDataRepository();
            List<StudentModel> advisees = data.GetAdvisees(adviser.AdviserId);
            tracks = data.GetTrackNames();
            courses = data.GetCourses();
            offerings = data.GetOfferings();
            records = data.GetRecordsByStudent(adviser.AdviserId);
            List<AdviserSemester> upcoming = data.GetSemesters().Where(s => s.StartDate.Date > DateTime.Today).ToList();

            if (advisees.Count == 0 || upcoming.Count == 0)
            {
                Controls.Add(AdviserUi.Card("Recommend courses", advisees.Count == 0
                    ? AdviserUi.Message(AlertKind.Info, "No advisees yet",
                        "Recommendations appear once the administrator assigns students to you.")
                    : AdviserUi.Message(AlertKind.Info, "No upcoming semester",
                        "There is no semester starting after today, so there is nothing to recommend for yet.")));
                eligibleGrid.Dispose();
                blockedGrid.Dispose();
                studentBox.Dispose();
                semesterBox.Dispose();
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
            studentBox.Margin = new Padding(0, 14, 24, 0);
            semesterBox.Margin = new Padding(0, 14, 0, 0);

            FlowLayoutPanel toolbar = AdviserUi.Toolbar(64);
            toolbar.Controls.Add(AdviserUi.ToolbarLabel("STUDENT", 20));
            toolbar.Controls.Add(studentBox);
            toolbar.Controls.Add(AdviserUi.ToolbarLabel("SEMESTER", 20));
            toolbar.Controls.Add(semesterBox);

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

            Controls.Add(columns);
            Controls.Add(toolbar);

            // attached after the first selection so the lists are built once here, not three times
            studentBox.SelectedIndexChanged += (sender, e) => Refill();
            semesterBox.SelectedIndexChanged += (sender, e) => Refill();
            Refill();
        }

        private void Refill()
        {
            eligibleGrid.Rows.Clear();
            blockedGrid.Rows.Clear();

            StudentModel student = (StudentModel)((ListItem)studentBox.SelectedItem).Value;
            AdviserSemester semester = (AdviserSemester)((ListItem)semesterBox.SelectedItem).Value;

            AdviserEligibility eligibility = new AdviserEligibility(courses, records[(student.StudentId ?? string.Empty).Trim()]);
            HashSet<Guid> offered;
            if (!offerings.TryGetValue(semester.Id, out offered))
            {
                offered = new HashSet<Guid>();
            }
            List<AdviserCourse> choices = eligibility.Choices(offered, student.SpecializationId);

            // courses offered in the same semester can count for each other's corequisites
            List<AdviserCourseCheck> checks = eligibility.CheckTogether(choices);
            foreach (AdviserCourseCheck check in checks)
            {
                AdviserCourse course = check.Course;
                if (check.IsEligible)
                {
                    eligibleGrid.Rows.Add(course.Code, course.Name, course.IsCommon ? "Common" : "Track");
                }
                else
                {
                    blockedGrid.Rows.Add(course.Code, course.Name, string.Join("; ", check.Unmet.Select(Missing)));
                }
            }

            int eligibleCount = checks.Count(c => c.IsEligible);
            blockedTitle.Text = "Not yet eligible (" + (checks.Count - eligibleCount) + ")";
            if (offered.Count == 0)
            {
                eligibleTitle.Text = "No courses are offered in " + semester.Name + " yet";
            }
            else if (choices.Count == 0)
            {
                string track;
                tracks.TryGetValue(student.SpecializationId, out track);
                eligibleTitle.Text = "Nothing left to take in " + semester.Name + " for the " + (track ?? "-") + " track";
            }
            else
            {
                eligibleTitle.Text = "Recommended for " + semester.Name + " (" + eligibleCount + ")";
            }
        }

        private static string Missing(AdviserRequisiteCheck check)
        {
            return (check.Type == RequisiteType.Prerequisite ? "Prerequisite " : "Corequisite ")
                + (check.RequiredCourse == null ? "(unknown course)" : check.RequiredCourse.Code)
                + (check.InSameSelection
                    ? " (offered too, but not eligible yet)"
                    : " (" + AdviserEligibility.StateText(check.State) + ")");
        }

        // a card whose title changes with the selection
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
            body.Controls.Add(grid);
            body.Controls.Add(title);
            return AdviserUi.Card(null, body);
        }
    }
}
