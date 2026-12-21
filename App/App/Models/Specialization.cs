using System;
using System.Collections.Generic;
using App.Data.Repositories;

namespace App.Models
{
    // A specialization track such as Programming or Database
    public class Specialization
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public List<Course> GetCurriculum()
        {
            return new CourseRepository().GetCurriculum(Id);
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
