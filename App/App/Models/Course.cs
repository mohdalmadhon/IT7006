using System;
using System.Collections.Generic;
using System.Linq;

namespace App.Models
{
    // A course in the catalog
    public class Course
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public Guid? SpecializationId { get; set; }
        public Specialization Specialization { get; set; }
        public List<CourseRequisite> Requisites { get; } = new List<CourseRequisite>();

        public bool IsCore()
        {
            return SpecializationId == null;
        }

        public List<Course> GetPrerequisites()
        {
            return Requisites.Where(r => r.Type == RequisiteType.Prerequisite).Select(r => r.RequiredCourse).ToList();
        }

        public List<Course> GetCorequisites()
        {
            return Requisites.Where(r => r.Type == RequisiteType.Corequisite).Select(r => r.RequiredCourse).ToList();
        }

        public override string ToString()
        {
            return Code + " " + Name;
        }
    }
}
