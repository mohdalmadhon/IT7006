using System;
using System.Collections.Generic;
using App.Data.Repositories;

namespace App.Models
{
    /// <summary>
    /// A specialization track such as Programming or Database.
    /// </summary>
    public class Specialization
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        /// <summary>
        /// Returns the core courses plus the courses of this track.
        /// </summary>
        public List<Course> GetCurriculum()
        {
            return new CourseRepository().GetCurriculum(Id);
        }

        /// <summary>
        /// Returns the specialization name.
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
