using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Services
{
    public static class RequisiteValidator
    {
        public static string Check(Course course, Course required, IEnumerable<CourseRequisite> draft, IEnumerable<Course> allCourses)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            if (required == null)
            {
                return "Choose the course that " + course.Code + " should require.";
            }

            List<CourseRequisite> current = (draft ?? Enumerable.Empty<CourseRequisite>()).ToList();
            if (required.Id == course.Id)
            {
                return "A course can't be a requisite of itself.";
            }
            if (current.Any(r => r.RequiredCourse != null && r.RequiredCourse.Id == required.Id))
            {
                return required.Code + " is already a requisite of " + course.Code + ".";
            }
            if (Requires(required.Id, course.Id, allCourses, course.Id, current))
            {
                return required.Code + " already requires " + course.Code
                    + ", so adding it would create a circular requisite.";
            }
            return null;
        }

        public static bool Requires(Guid from, Guid target, IEnumerable<Course> allCourses, Guid editedCourseId, IEnumerable<CourseRequisite> editedDraft)
        {
            Dictionary<Guid, List<Guid>> edges = new Dictionary<Guid, List<Guid>>();
            foreach (Course course in allCourses ?? Enumerable.Empty<Course>())
            {
                edges[course.Id] = course.Requisites
                    .Where(r => r.RequiredCourse != null)
                    .Select(r => r.RequiredCourse.Id)
                    .ToList();
            }
            edges[editedCourseId] = (editedDraft ?? Enumerable.Empty<CourseRequisite>())
                .Where(r => r.RequiredCourse != null)
                .Select(r => r.RequiredCourse.Id)
                .ToList();

            HashSet<Guid> seen = new HashSet<Guid>();
            Queue<Guid> queue = new Queue<Guid>();
            queue.Enqueue(from);
            while (queue.Count > 0)
            {
                Guid next = queue.Dequeue();
                if (next == target)
                {
                    return true;
                }
                if (!seen.Add(next))
                {
                    continue;
                }
                List<Guid> required;
                if (edges.TryGetValue(next, out required))
                {
                    foreach (Guid id in required)
                    {
                        queue.Enqueue(id);
                    }
                }
            }
            return false;
        }
    }
}
