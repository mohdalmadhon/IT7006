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
    // Adds a new semester with its year, number and dates
    public class NewSemesterDialog : BrutalDialog
    {
        private static readonly string[] DateFormats = { "dd/MM/yyyy", "d/M/yyyy" };

        private readonly List<Semester> existing;
        private readonly BrutalTextBox yearBox = TextField("e.g. 2027", 4);
        private readonly BrutalComboBox numberBox = new BrutalComboBox();
        private readonly BrutalTextBox startBox = TextField("DD/MM/YYYY", 10);
        private readonly BrutalTextBox endBox = TextField("DD/MM/YYYY", 10);
        private readonly FieldSlot yearField;
        private readonly FieldSlot numberField;
        private readonly FieldSlot startField;
        private readonly FieldSlot endField;

        public NewSemesterDialog(List<Semester> existing)
            : base("New semester", "CREATE SEMESTER", 720)
        {
            this.existing = existing ?? new List<Semester>();
            numberBox.SetOptions(new[]
            {
                new ListOption("1 (Spring)", 1),
                new ListOption("2 (Fall)", 2)
            });

            yearField = AddField("Year", yearBox, 0, 0);
            numberField = AddField("Semester number", numberBox, 1, 0);
            startField = AddField("Start date", startBox, 0, 1);
            endField = AddField("End date", endBox, 1, 1);

            Semester last = this.existing.OrderBy(s => s.StartDate).LastOrDefault();
            if (last != null)
            {
                int year = last.SemesterNumber == 2 ? last.Year + 1 : last.Year;
                yearBox.Text = year.ToString(CultureInfo.InvariantCulture);
                numberBox.SelectValue(last.SemesterNumber == 2 ? 1 : 2);
            }
        }

        public Semester CreatedSemester { get; private set; }

        // Validates the dates and saves the semester
        protected override bool Save()
        {
            bool valid = true;
            int year;
            if (!int.TryParse(yearBox.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out year) || year < 2000 || year > 2100)
            {
                yearField.ShowError("Enter a year between 2000 and 2100");
                valid = false;
            }
            else
            {
                yearField.ShowValid();
            }

            int number = numberBox.SelectedValue is int ? (int)numberBox.SelectedValue : 1;
            if (valid && existing.Any(s => s.Year == year && s.SemesterNumber == number))
            {
                numberField.ShowError((number == 1 ? "Spring " : "Fall ") + year + " already exists");
                valid = false;
            }
            else
            {
                numberField.ShowValid();
            }

            DateTime start;
            DateTime end;
            bool hasStart = Parse(startBox, startField, "Start date", out start);
            bool hasEnd = Parse(endBox, endField, "End date", out end);
            if (hasStart && hasEnd)
            {
                if (end <= start)
                {
                    endField.ShowError("End date must be after the start date");
                    startField.ShowError("Check the dates");
                    valid = false;
                }
                else
                {
                    Semester overlap = existing.FirstOrDefault(s => start <= s.EndDate.Date && end >= s.StartDate.Date);
                    if (overlap != null)
                    {
                        startField.ShowError("Dates overlap with " + overlap.Name);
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
