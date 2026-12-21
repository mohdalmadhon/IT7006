using System;
using System.Collections.Generic;
using System.Linq;

namespace App.Models
{
    // An academic semester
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

        public bool IsCurrent()
        {
            DateTime today = DateTime.Today;
            return today >= StartDate.Date && today <= EndDate.Date;
        }

        public bool IsOffered(Course course)
        {
            return course != null && OfferedCourses.Any(c => c.Id == course.Id);
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
