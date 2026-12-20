using System;
using System.Collections.Generic;
using System.Linq;

namespace App.Models
{
    /// <summary>
    /// An academic semester. Number 1 is spring and 2 is fall.
    /// </summary>
    public class Semester
    {
        public Guid Id { get; set; }
        public int Year { get; set; }
        public int SemesterNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<Course> OfferedCourses { get; } = new List<Course>();

        public string Name
        {
            get { return (SemesterNumber == 1 ? "Spring " : "Fall ") + Year; }
        }

        /// <summary>
        /// Returns true if today falls between the semester's start and end dates.
        /// </summary>
        public bool IsCurrent()
        {
            DateTime today = DateTime.Today;
            return today >= StartDate.Date && today <= EndDate.Date;
        }

        /// <summary>
        /// Returns true if the course is offered in this semester.
        /// </summary>
        public bool IsOffered(Course course)
        {
            return course != null && OfferedCourses.Any(c => c.Id == course.Id);
        }

        /// <summary>
        /// Returns the semester as "Spring 2027" or "Fall 2026".
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
