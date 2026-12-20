using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Services;

namespace App.Forms.Admin
{
    /// <summary>
    /// Edits the prerequisites and corequisites of one course.
    /// </summary>
    public class RequisitesDialog : BrutalDialog
    {
        private readonly Course course;
        private readonly List<Course> allCourses;
        private readonly List<CourseRequisite> draft;
        private readonly DataGridView grid;
        private readonly BrutalComboBox courseBox = new BrutalComboBox();
        private readonly BrutalComboBox typeBox = new BrutalComboBox();
        private readonly AlertBox errorBox = new AlertBox();

        /// <summary>
        /// Creates the dialog for a course, with the other courses to pick from.
        /// </summary>
        public RequisitesDialog(Course course, List<Course> allCourses)
            : base("Requisites · " + course.Code + " " + course.Name, "SAVE RULES", 960)
        {
            this.course = course;
            this.allCourses = allCourses ?? new List<Course>();
            draft = course.Requisites
                .Select(r => new CourseRequisite { RequiredCourse = r.RequiredCourse, Type = r.Type })
                .ToList();
            SecondaryAction.Text = "CLOSE";

            int left = 32;
            int width = ClientSize.Width - 64;

            grid = GridStyle.Create("Code", "Course", "Type");
            grid.Dock = DockStyle.None;
            grid.RowTemplate.Height = 46;
            GridStyle.UseMonoFont(grid, 0);
            GridStyle.UsePills(grid, 2);
            grid.Columns[1].FillWeight = 150;
            GridStyle.AddAction(grid, "✕", Theme.Surface, Theme.Main, 64, row =>
            {
                CourseRequisite requisite = GridStyle.TagOf<CourseRequisite>(row);
                if (requisite != null)
                {
                    BeginInvoke((Action)(() => RemoveRequisite(requisite)));
                }
            });
            GridStyle.ShowWhenEmpty(grid, () => course.Code + " has no requisites yet");
            grid.Bounds = new Rectangle(left, 20, width, 200);

            Label courseCaption = Caption("Add course", new Point(left, 236));
            Label typeCaption = Caption("Type", new Point(left + 470, 236));

            List<ListOption> courseOptions = new List<ListOption> { new ListOption("Select a course", null) };
            courseOptions.AddRange(this.allCourses
                .Where(c => c.Id != course.Id)
                .OrderBy(c => c.Code)
                .Select(c => new ListOption(c.Code + "  " + c.Name, c)));
            courseBox.SetOptions(courseOptions);
            courseBox.Bounds = new Rectangle(left, 262, 450, 52);

            typeBox.SetOptions(new[]
            {
                new ListOption("Prerequisite", RequisiteType.Prerequisite),
                new ListOption("Corequisite", RequisiteType.Corequisite)
            });
            typeBox.Bounds = new Rectangle(left + 470, 262, 250, 52);

            BrutalButton addButton = new BrutalButton
            {
                Text = "ADD",
                Font = Theme.Mono(9.5f, FontStyle.Bold),
                Bounds = new Rectangle(left + 740, 263, width - 740, 50)
            };
            addButton.Click += (sender, e) => AddRequisite();

            errorBox.Kind = AlertKind.Error;
            errorBox.Title = "Rule not allowed";
            errorBox.Bounds = new Rectangle(left, 332, width, 78);
            errorBox.Visible = false;

            courseBox.SelectedIndexChanged += (sender, e) => errorBox.Visible = false;

            Body.Controls.Add(grid);
            Body.Controls.Add(courseCaption);
            Body.Controls.Add(typeCaption);
            Body.Controls.Add(courseBox);
            Body.Controls.Add(typeBox);
            Body.Controls.Add(addButton);
            Body.Controls.Add(errorBox);
            BodyHeight = 428;

            Refill();
        }

        /// <summary>
        /// Saves the requisites, replacing the course's old rules.
        /// </summary>
        protected override bool Save()
        {
            try
            {
                new CourseRepository().ReplaceRequisites(course, draft);
                return true;
            }
            catch (DataAccessException ex)
            {
                return ShowDataError(ex, "Save requisites");
            }
        }

        /// <summary>
        /// Adds the selected course as a requisite after checking it does not create a cycle.
        /// </summary>
        private void AddRequisite()
        {
            Course required = courseBox.SelectedValue as Course;
            RequisiteType type = typeBox.SelectedValue is RequisiteType
                ? (RequisiteType)typeBox.SelectedValue
                : RequisiteType.Prerequisite;

            string problem = RequisiteValidator.Check(course, required, draft, allCourses);
            if (problem != null)
            {
                errorBox.Details = problem;
                errorBox.Visible = true;
                courseBox.State = FieldState.Error;
                return;
            }

            draft.Add(new CourseRequisite { RequiredCourse = required, Type = type });
            errorBox.Visible = false;
            courseBox.State = FieldState.Normal;
            courseBox.SelectedIndex = 0;
            Refill();
        }

        /// <summary>
        /// Removes a requisite from the draft list.
        /// </summary>
        private void RemoveRequisite(CourseRequisite requisite)
        {
            draft.Remove(requisite);
            errorBox.Visible = false;
            Refill();
        }

        /// <summary>
        /// Redraws the list of requisites.
        /// </summary>
        private void Refill()
        {
            grid.Rows.Clear();
            foreach (CourseRequisite requisite in draft.OrderBy(r => r.Type).ThenBy(r => r.RequiredCourse.Code))
            {
                int index = grid.Rows.Add(
                    requisite.RequiredCourse.Code,
                    requisite.RequiredCourse.Name,
                    requisite.Type == RequisiteType.Corequisite ? "COREQUISITE" : "PREREQUISITE");
                grid.Rows[index].Tag = requisite;
            }
        }

        /// <summary>
        /// Creates a caption label at a fixed position.
        /// </summary>
        private static Label Caption(string text, Point location)
        {
            return new Label
            {
                Text = text.ToUpperInvariant(),
                Location = location,
                AutoSize = true,
                Font = Theme.Mono(8f, FontStyle.Bold),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface
            };
        }
    }
}
