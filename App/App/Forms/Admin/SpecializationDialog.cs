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
    // Adds a new specialization track
    public class SpecializationDialog : BrutalDialog
    {
        private readonly List<Specialization> existing;
        private readonly BrutalTextBox nameBox = TextField("e.g. Data Science", 45);
        private readonly FieldSlot nameField;

        public SpecializationDialog(List<Specialization> existing)
            : base("Add specialization", "ADD", 640)
        {
            this.existing = existing ?? new List<Specialization>();
            nameField = AddField("Name", nameBox, 0, 0, 2);
        }

        public Specialization CreatedSpecialization { get; private set; }

        // Validates the name and saves the specialization
        protected override bool Save()
        {
            string name = nameBox.Text.Trim();
            if (InputValidator.IsEmpty(name))
            {
                nameField.ShowError("Name is required");
                return false;
            }
            if (!InputValidator.IsValidName(name, 45))
            {
                nameField.ShowError("Use letters and spaces only, up to 45 characters");
                return false;
            }
            if (existing.Any(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                nameField.ShowError("A specialization called “" + name + "” already exists");
                return false;
            }

            try
            {
                Specialization specialization = new Specialization { Name = name };
                new SpecializationRepository().Add(specialization);
                CreatedSpecialization = specialization;
                return true;
            }
            catch (DataAccessException ex)
            {
                return ShowDataError(ex, "Add specialization");
            }
        }
    }
}
