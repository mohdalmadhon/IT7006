using System;
using System.Collections.Generic;

namespace App.Models
{
    /// <summary>
    /// A course as the adviser screens need it: one row of the courses table plus its
    /// rows in course_prerequisite. Read by AdviserDataRepository; never saved.
    /// </summary>
    public class AdviserCourse
    {
        public AdviserCourse()
        {
            Requisites = new List<AdviserRequisite>();
        }

        /// <summary>courses.ID</summary>
        public Guid Id { get; set; }

        /// <summary>courses.code, for example IT7002.</summary>
        public string Code { get; set; }

        /// <summary>courses.name</summary>
        public string Name { get; set; }

        /// <summary>
        /// courses.specialization. Null for a common course that every student takes;
        /// otherwise the specialization (track) the course belongs to.
        /// </summary>
        public Guid? SpecializationId { get; set; }

        /// <summary>The course's prerequisites and corequisites (course_prerequisite rows).</summary>
        public List<AdviserRequisite> Requisites { get; private set; }

        /// <summary>True for a common course (no specialization).</summary>
        public bool IsCommon
        {
            get { return SpecializationId == null; }
        }

        /// <summary>
        /// True if the course is part of the given specialization's curriculum:
        /// a common course, or a course of that specialization.
        /// </summary>
        public bool IsInCurriculumOf(Guid specializationId)
        {
            return SpecializationId == null || SpecializationId.Value == specializationId;
        }
    }

    /// <summary>
    /// One course_prerequisite row: the course that must be taken first ('PRE') or
    /// alongside ('CO').
    /// </summary>
    public class AdviserRequisite
    {
        /// <summary>course_prerequisite.prereq_course_id</summary>
        public Guid RequiredCourseId { get; set; }

        /// <summary>course_prerequisite.type: 'PRE' is Prerequisite, 'CO' is Corequisite.</summary>
        public RequisiteType Type { get; set; }
    }

    /// <summary>
    /// A semester as the adviser screens need it: one row of the semesters table.
    /// </summary>
    public class AdviserSemester
    {
        /// <summary>semesters.ID</summary>
        public Guid Id { get; set; }

        /// <summary>semesters.year</summary>
        public int Year { get; set; }

        /// <summary>semesters.semester_number</summary>
        public int Number { get; set; }

        /// <summary>semesters.start_date</summary>
        public DateTime StartDate { get; set; }

        /// <summary>semesters.end_date</summary>
        public DateTime EndDate { get; set; }

        /// <summary>Display name built from the stored year and semester number, for example "2025 Semester 1".</summary>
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
        /// <summary>enrollments.student_id</summary>
        public string StudentId { get; set; }

        /// <summary>enrollments.course_id</summary>
        public Guid CourseId { get; set; }

        /// <summary>enrollments.semester_id</summary>
        public Guid SemesterId { get; set; }

        /// <summary>enrollments.grade. Null when no grade is stored.</summary>
        public string Grade { get; set; }

        /// <summary>enrollments.status</summary>
        public EnrollmentStatus Status { get; set; }
    }
}
