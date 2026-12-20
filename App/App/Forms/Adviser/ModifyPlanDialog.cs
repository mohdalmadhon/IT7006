using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Rules;
using App.Services;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Lets the adviser add or remove courses in a submitted plan before approving it.
    /// </summary>
    public class ModifyPlanDialog : BrutalDialog
    {
        private readonly PlanningData data;
        private readonly List<Course> choices;
        private readonly HashSet<Guid> selected;
        private readonly DataGridView grid;
        private readonly BrutalTextBox reasonBox = new BrutalTextBox { Multiline = true, MaxLength = 500 };
        private readonly AlertBox errorBox = new AlertBox();

        /// <summary>
        /// Creates the dialog with the plan's courses and the courses offered next semester.
        /// </summary>
        public ModifyPlanDialog(CoursePlan plan, List<Course> planCourses, PlanningData data)
            : base("Modify plan", "SAVE AND APPROVE", 860)
        {
            this.data = data;
            selected = new HashSet<Guid>(planCourses.Select(c => c.Id));
            choices = planCourses
                .Concat(data.Results.Select(r => r.Course))
                .GroupBy(c => c.Id)
                .Select(g => g.First())
                .OrderBy(c => c.Code)
                .ToList();

            int left = 32;
            int width = ClientSize.Width - 64;

            grid = GridStyle.Create(" ", "Code", "Course", "Status");
            grid.Dock = DockStyle.None;
            grid.RowTemplate.Height = 42;
            GridStyle.UseMonoFont(grid, 1);
            GridStyle.UsePills(grid, 3);
            grid.Columns[1].FillWeight = 60;
            grid.Columns[2].FillWeight = 160;
            grid.Columns[3].FillWeight = 70;
            GridStyle.UseCheckBoxes(grid, 0,
                row => Tagged(row) != null && selected.Contains(Tagged(row).Id),
                null,
                row =>
                {
                    Course course = Tagged(row);
                    if (course != null && !selected.Remove(course.Id))
                    {
                        selected.Add(course.Id);
                    }
                    errorBox.Visible = false;
                });
            foreach (Course course in choices)
            {
                EligibilityResult result = data.Validator.Evaluate(course, data.Context, false);
                int index = grid.Rows.Add(null, course.Code, course.Name, result.IsEligible ? "ELIGIBLE" : "BLOCKED");
                grid.Rows[index].Tag = course;
            }
            int gridHeight = Math.Min(300, grid.ColumnHeadersHeight + Math.Max(1, choices.Count) * grid.RowTemplate.Height + 4);
            grid.Bounds = new Rectangle(left, 20, width, gridHeight);

            int y = grid.Bottom + 16;
            Label caption = new Label
            {
                Text = "REASON FOR THE CHANGE",
                Font = Theme.Mono(8f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface,
                Bounds = new Rectangle(left, y, width, 20)
            };
            reasonBox.Bounds = new Rectangle(left, y + 24, width, 96);
            reasonBox.TextChanged += (sender, e) => { reasonBox.State = FieldState.Normal; errorBox.Visible = false; };

            errorBox.Kind = AlertKind.Error;
            errorBox.Bounds = new Rectangle(left, reasonBox.Bottom + 14, width, 76);
            errorBox.Visible = false;

            Body.Controls.Add(grid);
            Body.Controls.Add(caption);
            Body.Controls.Add(reasonBox);
            Body.Controls.Add(errorBox);
            BodyHeight = errorBox.Bottom + 12;
        }

        public List<Course> SelectedCourses
        {
            get { return choices.Where(c => selected.Contains(c.Id)).ToList(); }
        }

        public string Reason
        {
            get { return reasonBox.Text.Trim(); }
        }

        /// <summary>
        /// Validates the changed plan and saves it if every rule passes.
        /// </summary>
        protected override bool Save()
        {
            List<Course> courses = SelectedCourses;
            if (courses.Count == 0)
            {
                return Fail("Keep at least one course", "A plan needs at least one course. Decline it instead if nothing fits.");
            }

            List<EligibilityResult> results = data.CheckPlan(courses);
            EligibilityResult blocked = results.FirstOrDefault(r => !r.PrerequisitesMet);
            if (blocked != null)
            {
                return Fail(blocked.Course.Code + " isn't eligible", blocked.Summary);
            }
            EligibilityResult corequisite = results.FirstOrDefault(r => !r.CorequisitesMet);
            if (corequisite != null)
            {
                return Fail(corequisite.Course.Code + " needs its corequisite", corequisite.Summary);
            }

            if (InputValidator.IsEmpty(reasonBox.Text))
            {
                reasonBox.State = FieldState.Error;
                return Fail("Add a reason", "Tell the student why you changed their plan.");
            }
            return true;
        }

        /// <summary>
        /// Shows an error in the dialog and keeps it open.
        /// </summary>
        private bool Fail(string title, string details)
        {
            errorBox.Title = title;
            errorBox.Details = details;
            errorBox.Visible = true;
            return false;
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
