using System;
using System.Collections.Generic;
using System.Linq;

namespace App.Models
{
    /// <summary>
    /// A course in the catalog. Core courses have no specialization; track courses belong to one.
    /// </summary>
    public class Course
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public Guid? SpecializationId { get; set; }
        public Specialization Specialization { get; set; }
        public List<CourseRequisite> Requisites { get; } = new List<CourseRequisite>();

        /// <summary>
        /// Returns true if the course is shared by every specialization.
        /// </summary>
        public bool IsCore()
        {
            return SpecializationId == null;
        }

        /// <summary>
        /// Returns the courses that must be completed before this one.
        /// </summary>
        public List<Course> GetPrerequisites()
        {
            return Requisites.Where(r => r.Type == RequisiteType.Prerequisite).Select(r => r.RequiredCourse).ToList();
        }

        /// <summary>
        /// Returns the courses that must be taken before or together with this one.
        /// </summary>
        public List<Course> GetCorequisites()
        {
            return Requisites.Where(r => r.Type == RequisiteType.Corequisite).Select(r => r.RequiredCourse).ToList();
        }

        /// <summary>
        /// Returns the course as "code name".
        /// </summary>
        public override string ToString()
        {
            return Code + " " + Name;
        }
    }
}
