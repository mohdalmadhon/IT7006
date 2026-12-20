using System;
using System.Collections.Generic;
using System.Linq;
using App.Data.Repositories;
using App.Models;
using App.Rules;

namespace App.Services
{
    /// <summary>
    /// Everything needed to plan a semester for a student: record, offered courses and eligibility results.
    /// </summary>
    public class PlanningData
    {
        /// <summary>
        /// Creates the data and evaluates every offered course.
        /// </summary>
        private PlanningData(Student student, Semester semester, List<Enrollment> enrollments, List<Course> offered)
        {
            Student = student;
            Semester = semester;
            Enrollments = enrollments;
            Validator = new EligibilityValidator();
            Context = new EligibilityContext(enrollments);
            Offered = offered
                .Where(c => c.SpecializationId == null || c.SpecializationId == student.SpecializationId)
                .OrderBy(c => c.Code)
                .ToList();
            Results = Offered
                .Select(c => Validator.Evaluate(c, Context, false))
                .Where(r => r.BlockedReason == null)
                .ToList();
        }

        public Student Student { get; }

        public Semester Semester { get; }

        public List<Enrollment> Enrollments { get; }

        public List<Course> Offered { get; }

        public EligibilityValidator Validator { get; }

        public EligibilityContext Context { get; }

        public List<EligibilityResult> Results { get; }

        public List<EligibilityResult> Eligible
        {
            get { return Results.Where(r => r.IsEligible).ToList(); }
        }

        public List<EligibilityResult> Blocked
        {
            get { return Results.Where(r => !r.IsEligible).ToList(); }
        }

        /// <summary>
        /// Loads the student's record and the semester's offered courses from the database.
        /// </summary>
        public static PlanningData Load(Student student, Semester semester)
        {
            return Load(student, semester, new EnrollmentRepository().GetByStudent(student.StudentId));
        }

        /// <summary>
        /// Loads the semester's offered courses and uses the given enrollments.
        /// </summary>
        public static PlanningData Load(Student student, Semester semester, List<Enrollment> enrollments)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }
            List<Course> offered = semester == null ? new List<Course>() : new CourseRepository().GetOfferedCourses(semester);
            return new PlanningData(student, semester, enrollments ?? new List<Enrollment>(), offered);
        }

        /// <summary>
        /// Builds planning data from courses already loaded.
        /// </summary>
        public static PlanningData FromCourses(Student student, Semester semester, List<Enrollment> enrollments, List<Course> offered)
        {
            return new PlanningData(student, semester, enrollments ?? new List<Enrollment>(), offered ?? new List<Course>());
        }

        /// <summary>
        /// Returns the offered course with the given ID, or null.
        /// </summary>
        public Course FindOffered(Guid courseId)
        {
            return Offered.FirstOrDefault(c => c.Id == courseId);
        }

        /// <summary>
        /// Returns the eligibility result for a course, or null if it is not offered.
        /// </summary>
        public EligibilityResult ResultFor(Guid courseId)
        {
            return Results.FirstOrDefault(r => r.Course.Id == courseId);
        }

        /// <summary>
        /// Checks a set of courses as one plan.
        /// </summary>
        public List<EligibilityResult> CheckPlan(IEnumerable<Course> courses)
        {
            return Validator.CheckPlan(courses, Context);
        }

        /// <summary>
        /// Returns the course's prerequisites as text, marking those the student has completed.
        /// </summary>
        public string PrerequisiteText(Course course)
        {
            List<string> parts = course.Requisites
                .Where(r => r.Type == RequisiteType.Prerequisite && r.RequiredCourse != null)
                .Select(r => r.RequiredCourse.Name + (Context.HasCompleted(r.RequiredCourse.Id) ? " ✓" : " ✕"))
                .ToList();
            return parts.Count == 0 ? "—" : string.Join(", ", parts);
        }

        /// <summary>
        /// Returns the course's corequisites as text.
        /// </summary>
        public static string CorequisiteText(Course course)
        {
            List<string> parts = course.Requisites
                .Where(r => r.Type == RequisiteType.Corequisite && r.RequiredCourse != null)
                .Select(r => r.RequiredCourse.Name)
                .ToList();
            return parts.Count == 0 ? "—" : string.Join(", ", parts);
        }

        /// <summary>
        /// Explains why a course is recommended, for example "Next course in the Database track".
        /// </summary>
        public string RecommendationReason(EligibilityResult result, string trackName)
        {
            Course course = result.Course;
            if (Context.HasFailed(course.Id))
            {
                return course.IsCore() ? "Failed core course — retake" : "Failed before — retake";
            }
            List<string> corequisites = course.GetCorequisites()
                .Where(c => !Context.HasCompleted(c.Id) && !Context.IsTaking(c.Id))
                .Select(c => c.Code)
                .ToList();
            if (corequisites.Count > 0)
            {
                return "Take with " + string.Join(", ", corequisites) + " (corequisite)";
            }
            if (!course.IsCore())
            {
                return "Next course in the " + (trackName ?? "track") + " track";
            }
            return "Core course, requirements met";
        }
    }
}
