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
    /// Adds a new specialization track.
    /// </summary>
    public class SpecializationDialog : BrutalDialog
    {
        private readonly List<Specialization> existing;
        private readonly BrutalTextBox nameBox = TextField("e.g. Data Science", 45);
        private readonly FieldSlot nameSlot;

        /// <summary>
        /// Creates the dialog. existing is used to stop duplicate names.
        /// </summary>
        public SpecializationDialog(List<Specialization> existing)
            : base("Add specialization", "ADD", 640)
        {
            this.existing = existing ?? new List<Specialization>();
            nameSlot = AddField("Name", nameBox, 0, 0, 2);
        }

        public Specialization CreatedSpecialization { get; private set; }

        /// <summary>
        /// Validates the name and saves the specialization.
        /// </summary>
        protected override bool Save()
        {
            string name = nameBox.Text.Trim();
            if (InputValidator.IsEmpty(name))
            {
                nameSlot.ShowError("Name is required");
                return false;
            }
            if (!InputValidator.IsValidName(name, 45))
            {
                nameSlot.ShowError("Use letters and spaces only, up to 45 characters");
                return false;
            }
            if (existing.Any(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                nameSlot.ShowError("A specialization called “" + name + "” already exists");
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
