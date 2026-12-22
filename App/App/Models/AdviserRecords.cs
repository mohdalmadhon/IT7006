using System;
using System.Collections.Generic;

namespace App.Models
{
    /// <summary>
    /// A course with its prerequisites and corequisites, as the adviser screens read it.
    /// </summary>
    public class AdviserCourse
    {
        public AdviserCourse()
        {
            Requisites = new List<AdviserRequisite>();
        }

        public Guid Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        // null for a common course that every student takes
        public Guid? SpecializationId { get; set; }

        public List<AdviserRequisite> Requisites { get; private set; }

        public bool IsCommon
        {
            get { return SpecializationId == null; }
        }

        /// <summary>
        /// True for a common course or a course of the given specialization.
        /// </summary>
        public bool IsInCurriculumOf(Guid specializationId)
        {
            return SpecializationId == null || SpecializationId.Value == specializationId;
        }
    }

    /// <summary>
    /// One course_prerequisite row: a course that must be taken first ('PRE') or alongside ('CO').
    /// </summary>
    public class AdviserRequisite
    {
        public Guid RequiredCourseId { get; set; }

        public RequisiteType Type { get; set; }
    }

    /// <summary>
    /// One row of the semesters table.
    /// </summary>
    public class AdviserSemester
    {
        public Guid Id { get; set; }

        public int Year { get; set; }

        public int Number { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        // for example "2025 Semester 1"
        public string Name
        {
            get { return Year + " Semester " + Number; }
        }
    }

    /// <summary>
    /// One enrollments row of an advisee's academic record.
    /// </summary>
    public class AdviseeRecordEntry
    {
        public string StudentId { get; set; }

        public Guid CourseId { get; set; }

        public Guid SemesterId { get; set; }

        public string Grade { get; set; }

        public EnrollmentStatus Status { get; set; }
    }
}
