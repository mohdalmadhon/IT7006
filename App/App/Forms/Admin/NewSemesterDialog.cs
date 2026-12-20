using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using App.Data;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;

namespace App.Forms.Admin
{
    /// <summary>
    /// Adds a new semester with its year, number and dates.
    /// </summary>
    public class NewSemesterDialog : BrutalDialog
    {
        private static readonly string[] DateFormats = { "dd/MM/yyyy", "d/M/yyyy" };

        private readonly List<Semester> existing;
        private readonly BrutalTextBox yearBox = TextField("e.g. 2027", 4);
        private readonly BrutalComboBox numberBox = new BrutalComboBox();
        private readonly BrutalTextBox startBox = TextField("DD/MM/YYYY", 10);
        private readonly BrutalTextBox endBox = TextField("DD/MM/YYYY", 10);
        private readonly FieldSlot yearSlot;
        private readonly FieldSlot numberSlot;
        private readonly FieldSlot startSlot;
        private readonly FieldSlot endSlot;

        /// <summary>
        /// Creates the dialog. existing is used to stop duplicate semesters.
        /// </summary>
        public NewSemesterDialog(List<Semester> existing)
            : base("New semester", "CREATE SEMESTER", 720)
        {
            this.existing = existing ?? new List<Semester>();
            numberBox.SetOptions(new[]
            {
                new ListOption("1 (Spring)", 1),
                new ListOption("2 (Fall)", 2)
            });

            yearSlot = AddField("Year", yearBox, 0, 0);
            numberSlot = AddField("Semester number", numberBox, 1, 0);
            startSlot = AddField("Start date", startBox, 0, 1);
            endSlot = AddField("End date", endBox, 1, 1);

            Semester last = this.existing.OrderBy(s => s.StartDate).LastOrDefault();
            if (last != null)
            {
                int year = last.SemesterNumber == 2 ? last.Year + 1 : last.Year;
                yearBox.Text = year.ToString(CultureInfo.InvariantCulture);
                numberBox.SelectValue(last.SemesterNumber == 2 ? 1 : 2);
            }
        }

        public Semester CreatedSemester { get; private set; }

        /// <summary>
        /// Validates the dates and saves the semester.
        /// </summary>
        protected override bool Save()
        {
            bool valid = true;
            int year;
            if (!int.TryParse(yearBox.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out year) || year < 2000 || year > 2100)
            {
                yearSlot.ShowError("Enter a year between 2000 and 2100");
                valid = false;
            }
            else
            {
                yearSlot.ShowValid();
            }

            int number = numberBox.SelectedValue is int ? (int)numberBox.SelectedValue : 1;
            if (valid && existing.Any(s => s.Year == year && s.SemesterNumber == number))
            {
                numberSlot.ShowError((number == 1 ? "Spring " : "Fall ") + year + " already exists");
                valid = false;
            }
            else
            {
                numberSlot.ShowValid();
            }

            DateTime start;
            DateTime end;
            bool hasStart = Parse(startBox, startSlot, "Start date", out start);
            bool hasEnd = Parse(endBox, endSlot, "End date", out end);
            if (hasStart && hasEnd)
            {
                if (end <= start)
                {
                    endSlot.ShowError("End date must be after the start date");
                    startSlot.ShowError("Check the dates");
                    valid = false;
                }
                else
                {
                    Semester overlap = existing.FirstOrDefault(s => start <= s.EndDate.Date && end >= s.StartDate.Date);
                    if (overlap != null)
                    {
                        startSlot.ShowError("Dates overlap with " + overlap.Name);
                        valid = false;
                    }
                }
            }
            else
            {
                valid = false;
            }

            if (!valid)
            {
                return false;
            }

            Semester semester = new Semester { Year = year, SemesterNumber = number, StartDate = start, EndDate = end };
            try
            {
                new SemesterRepository().Add(semester);
                CreatedSemester = semester;
                return true;
            }
            catch (DataAccessException ex)
            {
                return ShowDataError(ex, "New semester");
            }
        }

        /// <summary>
        /// Reads a date from a text box, showing an error if it is not valid.
        /// </summary>
        private static bool Parse(BrutalTextBox box, FieldSlot slot, string label, out DateTime value)
        {
            if (InputValidator.IsEmpty(box.Text))
            {
                slot.ShowError(label + " is required");
                value = DateTime.MinValue;
                return false;
            }
            if (!DateTime.TryParseExact(box.Text.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
            {
                slot.ShowError("Use the format DD/MM/YYYY");
                return false;
            }
            slot.ShowValid();
            return true;
        }
    }
}
