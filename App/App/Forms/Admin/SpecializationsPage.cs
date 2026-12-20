using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Services;

namespace App.Forms.Admin
{
    /// <summary>
    /// Shows each specialization with its curriculum flowchart.
    /// </summary>
    public class SpecializationsPage : DashboardPage
    {
        private List<Specialization> specializations = new List<Specialization>();
        private List<Course> courses = new List<Course>();
        private Guid? selectedId;

        /// <summary>
        /// Builds the page and loads the specializations.
        /// </summary>
        public SpecializationsPage()
        {
            Reload();
        }

        /// <summary>
        /// Reloads specializations and courses from the database.
        /// </summary>
        private void Reload()
        {
            specializations = new SpecializationRepository().GetAll();
            courses = new CourseRepository().GetAll();
            if (!selectedId.HasValue || specializations.All(s => s.Id != selectedId.Value))
            {
                selectedId = specializations.Count > 0 ? specializations[0].Id : (Guid?)null;
            }
            Build();
        }

        /// <summary>
        /// Builds the page for the selected specialization.
        /// </summary>
        private void Build()
        {
            ClearRows();

            ToggleGroup tabs = new ToggleGroup(specializations.Select(s => s.Name));
            int selectedIndex = specializations.FindIndex(s => selectedId.HasValue && s.Id == selectedId.Value);
            if (selectedIndex >= 0)
            {
                tabs.Select(selectedIndex);
            }

            BrutalButton addButton = PrimaryButton("+  ADD SPECIALIZATION");
            addButton.Click += (sender, e) => BeginInvoke((Action)AddSpecialization);
            BrutalButton assignButton = SecondaryButton("+  ASSIGN COURSE");
            assignButton.Click += (sender, e) => BeginInvoke((Action)AssignCourse);

            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(tabs, 0);
            toolbar.AddRight(addButton, 0);
            toolbar.AddRight(assignButton, 0);
            AddToolbar(toolbar);

            Specialization selected = specializations.FirstOrDefault(s => selectedId.HasValue && s.Id == selectedId.Value);
            if (selected == null)
            {
                Panel empty = new Panel { BackColor = Theme.Surface };
                empty.Controls.Add(Alert(AlertKind.Info, "No specializations yet",
                    "Add a specialization, then assign courses to it to build its curriculum flowchart."));
                AddFill(Card("Curriculum flowchart", empty));
                return;
            }

            CurriculumFlowchart chart = new CurriculumFlowchart();
            chart.SetCurriculum(selected.Name, StudentProgress.CurriculumFor(selected.Id, courses));
            Panel scroller = new Panel { AutoScroll = true, BackColor = Theme.Surface };
            chart.Location = new System.Drawing.Point(0, 4);
            scroller.Controls.Add(chart);
            AddFill(Card(selected.Name + " track · curriculum flowchart", scroller));

            tabs.SelectionChanged += (sender, e) =>
            {
                if (tabs.SelectedIndex >= 0 && tabs.SelectedIndex < specializations.Count)
                {
                    selectedId = specializations[tabs.SelectedIndex].Id;
                    BeginInvoke((Action)Build);
                }
            };
        }

        /// <summary>
        /// Opens the dialog to add a specialization.
        /// </summary>
        private void AddSpecialization()
        {
            using (SpecializationDialog dialog = new SpecializationDialog(specializations))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    if (dialog.CreatedSpecialization != null)
                    {
                        selectedId = dialog.CreatedSpecialization.Id;
                    }
                    TryRun("Reload specializations", Reload);
                    Toast("Specialization added", "Assign courses to build its curriculum.");
                }
            }
        }

        /// <summary>
        /// Opens the dialog to assign a course to a track.
        /// </summary>
        private void AssignCourse()
        {
            using (AssignCourseDialog dialog = new AssignCourseDialog(courses, specializations, selectedId))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    if (dialog.AssignedTrack.HasValue)
                    {
                        selectedId = dialog.AssignedTrack;
                    }
                    TryRun("Reload specializations", Reload);
                    Toast("Course assigned", "The curriculum flowchart was updated.");
                }
            }
        }
    }
}
