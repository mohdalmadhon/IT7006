using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Services
{
    /// <summary>
    /// Works out which year column each course belongs to in a curriculum flowchart.
    /// </summary>
    public static class CurriculumLayout
    {
        public const int Years = 4;

        /// <summary>
        /// Places each course in a year so that it comes after its prerequisites and with its corequisites.
        /// </summary>
        public static Dictionary<Guid, int> AssignYears(IEnumerable<Course> curriculum)
        {
            Dictionary<Guid, Course> byId = new Dictionary<Guid, Course>();
            foreach (Course course in curriculum ?? Enumerable.Empty<Course>())
            {
                byId[course.Id] = course;
            }

            Dictionary<Guid, int> levels = new Dictionary<Guid, int>();
            // Work out a level for every course; level 0 means it has no prerequisites in this curriculum.
            foreach (Course course in byId.Values)
            {
                LevelOf(course, byId, levels, new HashSet<Guid>());
            }

            // pair.Key, pair => Math.Min(Years, pair.Value + 1)); => Turn levels into years 1 to 4; very long chains are kept in the last year.
            return levels.ToDictionary(pair => pair.Key, pair => Math.Min(Years, pair.Value + 1));
        }

        /// <summary>
        /// Returns a course's year, working through its requisites recursively and stopping on cycles.
        /// </summary>
        private static int LevelOf(Course course, Dictionary<Guid, Course> byId, Dictionary<Guid, int> levels, HashSet<Guid> visiting)
        {
            int known;
            if (levels.TryGetValue(course.Id, out known))
            {
                return known;
            }
            // A course already being visited means a requisite cycle; stop here instead of looping forever.
            if (!visiting.Add(course.Id))
            {
                return 0;
            }

            int level = 0;
            foreach (CourseRequisite requisite in course.Requisites)
            {
                Course required;
                if (requisite.RequiredCourse == null || !byId.TryGetValue(requisite.RequiredCourse.Id, out required))
                {
                    continue;
                }
                int requiredLevel = LevelOf(required, byId, levels, visiting);
                // A prerequisite pushes the course one year later; a corequisite keeps it in the same year.
                level = Math.Max(level, requisite.Type == RequisiteType.Prerequisite ? requiredLevel + 1 : requiredLevel);
            }

            visiting.Remove(course.Id);
            levels[course.Id] = level;
            return level;
        }
    }
}
