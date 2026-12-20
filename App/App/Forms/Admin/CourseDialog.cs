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
    /// <summary>
    /// Adds or edits a course: code, name and specialization.
    /// </summary>
    public class CourseDialog : BrutalDialog
    {
        private readonly Course existing;
        private readonly List<Course> allCourses;
        private readonly BrutalTextBox codeBox = TextField("e.g. IT7041", 6);
        private readonly BrutalTextBox nameBox = TextField("e.g. Database Administration", 45);
        private readonly BrutalComboBox specializationBox = new BrutalComboBox();
        private readonly FieldSlot codeSlot;
        private readonly FieldSlot nameSlot;
        private readonly FieldSlot specializationSlot;

        /// <summary>
        /// Creates the dialog. existing is null when adding a new course.
        /// </summary>
        public CourseDialog(Course existing, List<Course> allCourses, List<Specialization> specializations)
            : base(existing == null ? "Add course" : "Edit course", "SAVE COURSE", 680)
        {
            this.existing = existing;
            this.allCourses = allCourses ?? new List<Course>();

            List<ListOption> options = new List<ListOption> { new ListOption("Core (every track)", null) };
            options.AddRange((specializations ?? new List<Specialization>()).Select(s => new ListOption(s.Name, s.Id)));
            specializationBox.SetOptions(options);

            codeSlot = AddField("Course code", codeBox, 0, 0, 2);
            nameSlot = AddField("Course name", nameBox, 0, 1, 2);
            specializationSlot = AddField("Specialization", specializationBox, 0, 2, 2);
            specializationSlot.Hint = "Choose “Core” if every track takes this course";

            if (existing != null)
            {
                codeBox.Text = existing.Code;
                nameBox.Text = existing.Name;
                specializationBox.SelectValue(existing.SpecializationId.HasValue ? (object)existing.SpecializationId.Value : null);
            }
        }

        /// <summary>
        /// Validates the fields and saves the course.
        /// </summary>
        protected override bool Save()
        {
            Guid currentId = existing == null ? Guid.Empty : existing.Id;
            string code = codeBox.Text.Trim().ToUpperInvariant();
            string name = nameBox.Text.Trim();
            bool valid = true;

            if (InputValidator.IsEmpty(code))
            {
                valid = Fail(codeSlot, "Course code is required");
            }
            else if (!InputValidator.IsValidCourseCode(code))
            {
                valid = Fail(codeSlot, "Use 2 capital letters and 4 digits, e.g. IT7041");
            }
            else if (allCourses.Any(c => c.Id != currentId && string.Equals(c.Code, code, StringComparison.OrdinalIgnoreCase)))
            {
                valid = Fail(codeSlot, "A course with the code " + code + " already exists");
            }
            else
            {
                codeSlot.ShowValid();
            }

            if (InputValidator.IsEmpty(name))
            {
                valid = Fail(nameSlot, "Course name is required");
            }
            else if (!InputValidator.HasMaxLength(name, 45))
            {
                valid = Fail(nameSlot, "Keep the name under 45 characters");
            }
            else if (allCourses.Any(c => c.Id != currentId && string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                valid = Fail(nameSlot, "Another course already uses this name");
            }
            else
            {
                nameSlot.ShowValid();
            }

            if (!valid)
            {
                return false;
            }

            Course course = existing ?? new Course();
            course.Code = code;
            course.Name = name;
            course.SpecializationId = specializationBox.SelectedValue as Guid?;

            try
            {
                CourseRepository repository = new CourseRepository();
                if (existing == null)
                {
                    repository.Add(course);
                }
                else
                {
                    repository.Update(course);
                }
                return true;
            }
            catch (DataAccessException ex)
            {
                return ShowDataError(ex, existing == null ? "Add course" : "Edit course");
            }
        }

        /// <summary>
        /// Shows an error under a field and keeps the dialog open.
        /// </summary>
        private static bool Fail(FieldSlot slot, string message)
        {
            slot.ShowError(message);
            return false;
        }
    }
}
