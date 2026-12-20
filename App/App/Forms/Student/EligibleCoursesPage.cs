using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Rules;
using App.Services;
using StudentModel = App.Models.Student;

namespace App.Forms.Student
{
    /// <summary>
    /// Lists every course offered next semester and whether the student can take it.
    /// </summary>
    public class EligibleCoursesPage : DashboardPage, IPageHeading
    {
        private readonly StudentModel student;
        private readonly List<Enrollment> enrollments;
        private readonly List<Semester> semesters;
        private readonly string trackName;
        private Semester selected;
        private int filter;

        /// <summary>
        /// Builds the page for the given student.
        /// </summary>
        public EligibleCoursesPage(StudentModel student)
        {
            this.student = student;
            enrollments = new EnrollmentRepository().GetByStudent(student.StudentId);
            semesters = new SemesterRepository().GetAll().Where(s => s.StartDate.Date > DateTime.Today).ToList();
            Specialization track = new SpecializationRepository().GetById(student.SpecializationId);
            trackName = track == null ? "Core" : track.Name;
            selected = semesters.FirstOrDefault();
            Build();
        }

        public string Heading
        {
            get { return null; }
        }

        public string Subtitle
        {
            get
            {
                return selected == null
                    ? "No upcoming semester yet"
                    : "Courses offered in " + selected.Name + " · checked against your record";
            }
        }

        /// <summary>
        /// Loads the data and builds the eligible and blocked course lists.
        /// </summary>
        private void Build()
        {
            ClearRows();
            if (selected == null)
            {
                Panel empty = new Panel { BackColor = Theme.Surface };
                empty.Controls.Add(Alert(AlertKind.Info, "No upcoming semester yet",
                    "The administrator hasn't opened the next semester. Check back later."));
                AddFill(Card(null, empty));
                RefreshHeading();
                return;
            }

            PlanningData data = PlanningData.Load(student, selected, enrollments);
            List<EligibilityResult> eligible = data.Eligible;
            List<EligibilityResult> blocked = data.Blocked;

            ToggleGroup toggles = new ToggleGroup(new[]
            {
                "All (" + data.Results.Count + ")",
                "Eligible (" + eligible.Count + ")",
                "Blocked (" + blocked.Count + ")"
            });
            toggles.Select(filter);

            BrutalComboBox semesterBox = new BrutalComboBox();
            semesterBox.SetOptions(semesters.Select(s => new ListOption(s.Name, s.Id)));
            semesterBox.SelectValue(selected.Id);

            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(toggles, 0);
            toolbar.AddRight(semesterBox, 260);
            AddToolbar(toolbar);

            DataGridView grid = GridStyle.Create("Code", "Course", "Prerequisites", "Corequisite", "Status");
            grid.RowTemplate.Height = 48;
            GridStyle.UseMonoFont(grid, 0);
            GridStyle.UsePills(grid, 4);
            grid.Columns[0].FillWeight = 55;
            grid.Columns[1].FillWeight = 150;
            grid.Columns[2].FillWeight = 140;
            grid.Columns[3].FillWeight = 90;
            grid.Columns[4].FillWeight = 70;
            GridStyle.AddAction(grid, "DETAILS", Theme.Surface, Theme.Main, 104, row =>
            {
                EligibilityResult result = GridStyle.TagOf<EligibilityResult>(row);
                if (result != null)
                {
                    BeginInvoke((Action)(() => ShowDetails(result, data)));
                }
            });
            GridStyle.ShowWhenEmpty(grid, () => data.Results.Count == 0
                ? "No courses from your track are offered in " + selected.Name
                : "No courses in this list");
            grid.CellDoubleClick += (sender, e) =>
            {
                EligibilityResult result = e.RowIndex >= 0 ? GridStyle.TagOf<EligibilityResult>(grid.Rows[e.RowIndex]) : null;
                if (result != null)
                {
                    BeginInvoke((Action)(() => ShowDetails(result, data)));
                }
            };
            AddFill(Card(null, grid));

            AlertBox help = new AlertBox
            {
                Kind = AlertKind.Info,
                Title = "How eligibility works",
                Details = "A course is eligible when all its prerequisites are completed. A corequisite must be taken in the same semester or completed before.",
                BackColor = Theme.Background
            };
            help.Margin = new Padding(0, 18, 0, 0);
            AddRow(help, new RowStyle(SizeType.Absolute, 90f));

            Action refill = () =>
            {
                grid.Rows.Clear();
                IEnumerable<EligibilityResult> rows = filter == 1 ? eligible : filter == 2 ? blocked : data.Results;
                foreach (EligibilityResult result in rows)
                {
                    int index = grid.Rows.Add(
                        result.Course.Code,
                        result.Course.Name,
                        data.PrerequisiteText(result.Course),
                        PlanningData.CorequisiteText(result.Course),
                        result.IsEligible ? "ELIGIBLE" : "BLOCKED");
                    grid.Rows[index].Tag = result;
                }
            };

            toggles.SelectionChanged += (sender, e) => { filter = toggles.SelectedIndex; refill(); };
            semesterBox.SelectedIndexChanged += (sender, e) =>
            {
                Semester chosen = semesters.FirstOrDefault(s => Equals(s.Id, semesterBox.SelectedValue));
                if (chosen != null && chosen.Id != selected.Id)
                {
                    selected = chosen;
                    BeginInvoke((Action)(() => TryRun("Load eligible courses", Build)));
                }
            };
            refill();
            RefreshHeading();
        }

        /// <summary>
        /// Opens the details dialog for a course.
        /// </summary>
        private void ShowDetails(EligibilityResult result, PlanningData data)
        {
            using (CourseDetailsDialog dialog = new CourseDetailsDialog(result, data, trackName))
            {
                dialog.ShowDialog(FindForm());
            }
        }
    }
}
