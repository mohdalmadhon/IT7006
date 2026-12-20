using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;

namespace App.Forms.Admin
{
    /// <summary>
    /// Lists the course catalog and lets the administrator add, edit and delete courses and their requisites.
    /// </summary>
    public class CourseCatalogPage : DashboardPage
    {
        private static readonly object CoreFilter = new object();

        private readonly BrutalTextBox searchBox;
        private readonly BrutalComboBox specializationBox = new BrutalComboBox();
        private readonly DataGridView grid;
        private List<Course> courses = new List<Course>();
        private List<Specialization> specializations = new List<Specialization>();

        /// <summary>
        /// Builds the page and loads the catalog.
        /// </summary>
        public CourseCatalogPage()
        {
            searchBox = SearchBox("Search code or name");
            BrutalButton addButton = PrimaryButton("+  ADD COURSE");
            addButton.Click += (sender, e) => OpenCourseDialog(null);

            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(searchBox, 400);
            toolbar.AddLeft(specializationBox, 300);
            toolbar.AddRight(addButton, 0);
            AddToolbar(toolbar);

            grid = GridStyle.Create("Code", "Course", "Specialization", "Requisites");
            grid.RowTemplate.Height = 48;
            GridStyle.UseMonoFont(grid, 0);
            GridStyle.UsePills(grid, 2);
            grid.Columns[0].FillWeight = 55;
            grid.Columns[1].FillWeight = 150;
            grid.Columns[2].FillWeight = 85;
            grid.Columns[3].FillWeight = 130;
            GridStyle.AddAction(grid, "EDIT", Theme.Surface, Theme.Main, 84, row =>
            {
                Course course = GridStyle.TagOf<Course>(row);
                if (course != null)
                {
                    BeginInvoke((Action)(() => OpenCourseDialog(course)));
                }
            });
            GridStyle.AddAction(grid, "REQUISITES", Theme.Surface, Theme.Main, 130, row =>
            {
                Course course = GridStyle.TagOf<Course>(row);
                if (course != null)
                {
                    BeginInvoke((Action)(() => OpenRequisites(course)));
                }
            });
            GridStyle.ShowWhenEmpty(grid, () => courses.Count == 0
                ? "The catalog is empty. Add the first course."
                : "No courses match your search");
            grid.CellDoubleClick += (sender, e) =>
            {
                Course course = e.RowIndex >= 0 ? GridStyle.TagOf<Course>(grid.Rows[e.RowIndex]) : null;
                if (course != null)
                {
                    BeginInvoke((Action)(() => OpenCourseDialog(course)));
                }
            };
            AddFill(Card(null, grid));

            searchBox.TextChanged += (sender, e) => Refill();
            specializationBox.SelectedIndexChanged += (sender, e) => Refill();
            Reload();
        }

        /// <summary>
        /// Reloads courses and specializations from the database.
        /// </summary>
        private void Reload()
        {
            object selected = specializationBox.SelectedValue;
            courses = new CourseRepository().GetAll();
            specializations = new SpecializationRepository().GetAll();

            List<ListOption> options = new List<ListOption>
            {
                new ListOption("All specializations", null),
                new ListOption("Core", CoreFilter)
            };
            options.AddRange(specializations.Select(s => new ListOption(s.Name, s.Id)));
            specializationBox.SetOptions(options);
            specializationBox.SelectValue(selected);
            Refill();
        }

        /// <summary>
        /// Refills the course grid using the current search and filter.
        /// </summary>
        private void Refill()
        {
            object filter = specializationBox.SelectedValue;
            grid.Rows.Clear();
            foreach (Course course in courses.Where(c =>
                (filter == null
                    || (filter == CoreFilter && c.IsCore())
                    || (c.SpecializationId.HasValue && Equals(c.SpecializationId.Value, filter)))
                && Matches(searchBox.Text, c.Code, c.Name)))
            {
                int index = grid.Rows.Add(
                    course.Code,
                    course.Name,
                    course.IsCore() || course.Specialization == null ? "CORE" : course.Specialization.Name,
                    RequisiteText(course));
                grid.Rows[index].Tag = course;
            }
        }

        /// <summary>
        /// Opens the dialog to add a new course or edit an existing one.
        /// </summary>
        private void OpenCourseDialog(Course course)
        {
            using (CourseDialog dialog = new CourseDialog(course, courses, specializations))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    TryRun("Reload courses", Reload);
                    Toast(course == null ? "Course added" : "Course saved", "The catalog is up to date.");
                }
            }
        }

        /// <summary>
        /// Opens the dialog to edit a course's prerequisites and corequisites.
        /// </summary>
        private void OpenRequisites(Course course)
        {
            using (RequisitesDialog dialog = new RequisitesDialog(course, courses))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    TryRun("Reload courses", Reload);
                    Toast("Requisite rules saved", course.Code + " " + course.Name);
                }
            }
        }

        /// <summary>
        /// Returns a course's requisites as short text, such as "PRE IT6002, CO IT7002".
        /// </summary>
        public static string RequisiteText(Course course)
        {
            if (course.Requisites.Count == 0)
            {
                return "—";
            }
            return string.Join(", ", course.Requisites
                .OrderBy(r => r.Type)
                .ThenBy(r => r.RequiredCourse.Code)
                .Select(r => r.RequiredCourse.Code + (r.Type == RequisiteType.Corequisite ? " (co)" : " (pre)")));
        }
    }
}
