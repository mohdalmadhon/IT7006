using System;
using System.Collections.Generic;
using System.Linq;
using App.Data;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;

namespace App.Forms.Admin
{
    // Assigns a course to a specialization track or makes it a core course
    public class AssignCourseDialog : BrutalDialog
    {
        private readonly BrutalComboBox courseBox = new BrutalComboBox();
        private readonly BrutalComboBox specializationBox = new BrutalComboBox();
        private readonly FieldSlot courseField;

        public AssignCourseDialog(List<Course> courses, List<Specialization> specializations, Guid? selectedTrack)
            : base("Assign course to track", "ASSIGN", 680)
        {
            List<ListOption> courseOptions = new List<ListOption> { new ListOption("Select a course", null) };
            courseOptions.AddRange((courses ?? new List<Course>())
                .OrderBy(c => c.Code)
                .Select(c => new ListOption(c.Code + "  " + c.Name, c)));
            courseBox.SetOptions(courseOptions);

            List<ListOption> trackOptions = new List<ListOption> { new ListOption("Core (every track)", null) };
            trackOptions.AddRange((specializations ?? new List<Specialization>()).Select(s => new ListOption(s.Name, s.Id)));
            specializationBox.SetOptions(trackOptions);
            if (selectedTrack.HasValue)
            {
                specializationBox.SelectValue(selectedTrack.Value);
            }

            courseField = AddField("Course", courseBox, 0, 0, 2);
            FieldSlot trackField = AddField("Specialization", specializationBox, 0, 1, 2);
            trackField.Hint = "The flowchart places the course in a year from its prerequisites";
            courseBox.SelectedIndexChanged += (sender, e) => ShowCurrentTrack(courseField);
        }

        public Guid? AssignedTrack { get; private set; }

        // Saves the course's new track
        protected override bool Save()
        {
            Course course = courseBox.SelectedValue as Course;
            if (course == null)
            {
                courseField.ShowError("Choose the course to assign");
                return false;
            }

            Guid? track = specializationBox.SelectedValue as Guid?;
            if (course.SpecializationId == track)
            {
                courseField.ShowError(course.Code + " is already in this track");
                return false;
            }

            try
            {
                course.SpecializationId = track;
                new CourseRepository().Update(course);
                AssignedTrack = track;
                return true;
            }
            catch (DataAccessException ex)
            {
                return ShowDataError(ex, "Assign course");
            }
        }

        private void ShowCurrentTrack(FieldSlot slot)
        {
            Course course = courseBox.SelectedValue as Course;
            if (course == null)
            {
                slot.Hint = string.Empty;
                return;
            }
            slot.Hint = course.IsCore() || course.Specialization == null
                ? "Currently a core course"
                : "Currently in the " + course.Specialization.Name + " track";
        }
    }
}
