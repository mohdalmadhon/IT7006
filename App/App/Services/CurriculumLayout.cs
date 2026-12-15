using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Services
{
    public static class CurriculumLayout
    {
        public const int Years = 4;

        public static Dictionary<Guid, int> AssignYears(IEnumerable<Course> curriculum)
        {
            Dictionary<Guid, Course> byId = new Dictionary<Guid, Course>();
            foreach (Course course in curriculum ?? Enumerable.Empty<Course>())
            {
                byId[course.Id] = course;
            }

            Dictionary<Guid, int> levels = new Dictionary<Guid, int>();
            foreach (Course course in byId.Values)
            {
                LevelOf(course, byId, levels, new HashSet<Guid>());
            }

            return levels.ToDictionary(pair => pair.Key, pair => Math.Min(Years, pair.Value + 1));
        }

        private static int LevelOf(Course course, Dictionary<Guid, Course> byId, Dictionary<Guid, int> levels, HashSet<Guid> visiting)
        {
            int known;
            if (levels.TryGetValue(course.Id, out known))
            {
                return known;
            }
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
                level = Math.Max(level, requisite.Type == RequisiteType.Prerequisite ? requiredLevel + 1 : requiredLevel);
            }

            visiting.Remove(course.Id);
            levels[course.Id] = level;
            return level;
        }
    }
}
