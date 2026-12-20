using System;
using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Services
{
    /// <summary>
    /// Checks requisite rules entered by the administrator before they are saved.
    /// </summary>
    public static class RequisiteValidator
    {
        /// <summary>
        /// Returns an error message if the new rule is not allowed (missing, duplicate, itself or a cycle), otherwise null.
        /// </summary>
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
            // If the chosen course already depends on this one, adding the rule would make a circle.
            if (Requires(required.Id, course.Id, allCourses, course.Id, current))
            {
                return required.Code + " already requires " + course.Code
                    + ", so adding it would create a circular requisite.";
            }
            return null;
        }

        /// <summary>
        /// Returns true if one course depends on another through any chain of requisites.
        /// </summary>
        public static bool Requires(Guid from, Guid target, IEnumerable<Course> allCourses, Guid editedCourseId, IEnumerable<CourseRequisite> editedDraft)
        {
            // Build a graph: each course points to the courses it requires. The course being edited uses its unsaved draft.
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
            // Breadth-first search from "from"; reaching "target" means "from" depends on it.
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
