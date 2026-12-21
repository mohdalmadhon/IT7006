using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using App.Models;

namespace App.Data.Repositories
{
    /// <summary>
    /// Read-only queries used by the adviser screens: advisees, specializations (tracks),
    /// the course catalog with its requisites, semesters, course offerings, the advisees'
    /// academic records and their course plans.
    ///
    /// It never writes to the database. Adviser decisions on plans are saved through
    /// CoursePlanRepository.
    /// </summary>
    public class AdviserDataRepository
    {
        private const int AdviserIdLength = 20;

        private static DatabaseConnection Db
        {
            get { return DatabaseConnection.GetInstance(); }
        }

        /// <summary>
        /// Returns the students assigned to the adviser (students.adviser_id), ordered by name.
        /// Uses the shared UserRepository so students are built the same way as everywhere else.
        /// </summary>
        public List<Student> GetAdvisees(string adviserId)
        {
            if (string.IsNullOrWhiteSpace(adviserId))
            {
                return new List<Student>();
            }
            string id = adviserId.Trim();
            return new UserRepository().GetAll()
                .OfType<Student>()
                .Where(s => string.Equals((s.AdviserId ?? string.Empty).Trim(), id, StringComparison.OrdinalIgnoreCase))
                .OrderBy(s => s.GetFullName(), StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// Returns every specialization (track) name by its ID.
        /// </summary>
        public Dictionary<Guid, string> GetTrackNames()
        {
            Dictionary<Guid, string> tracks = new Dictionary<Guid, string>();
            using (SqlConnection connection = Db.GetConnection())
            using (SqlCommand command = new SqlCommand("SELECT ID, name FROM specializations", connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    tracks[reader.GetGuid(0)] = reader.GetString(1);
                }
            }
            return tracks;
        }

        /// <summary>
        /// Returns every course with its prerequisites and corequisites, ordered by code.
        /// </summary>
        public List<AdviserCourse> GetCourses()
        {
            List<AdviserCourse> courses = new List<AdviserCourse>();
            Dictionary<Guid, AdviserCourse> byId = new Dictionary<Guid, AdviserCourse>();
            using (SqlConnection connection = Db.GetConnection())
            {
                using (SqlCommand command = new SqlCommand(
                    "SELECT ID, code, name, specialization FROM courses ORDER BY code", connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AdviserCourse course = new AdviserCourse
                        {
                            Id = reader.GetGuid(0),
                            Code = reader.GetString(1),
                            Name = reader.GetString(2),
                            SpecializationId = reader.IsDBNull(3) ? (Guid?)null : reader.GetGuid(3)
                        };
                        courses.Add(course);
                        byId[course.Id] = course;
                    }
                }

                using (SqlCommand command = new SqlCommand(
                    "SELECT course_id, prereq_course_id, type FROM course_prerequisite", connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AdviserCourse course;
                        if (byId.TryGetValue(reader.GetGuid(0), out course))
                        {
                            course.Requisites.Add(new AdviserRequisite
                            {
                                RequiredCourseId = reader.GetGuid(1),
                                Type = ParseRequisiteType(reader.GetString(2))
                            });
                        }
                    }
                }
            }
            return courses;
        }

        /// <summary>
        /// Returns every semester, oldest first.
        /// </summary>
        public List<AdviserSemester> GetSemesters()
        {
            List<AdviserSemester> semesters = new List<AdviserSemester>();
            using (SqlConnection connection = Db.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT ID, year, semester_number, start_date, end_date FROM semesters ORDER BY start_date", connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    semesters.Add(new AdviserSemester
                    {
                        Id = reader.GetGuid(0),
                        Year = reader.GetInt32(1),
                        Number = reader.GetInt32(2),
                        StartDate = reader.GetDateTime(3),
                        EndDate = reader.GetDateTime(4)
                    });
                }
            }
            return semesters;
        }

        /// <summary>
        /// Returns the courses offered in each semester (course_offerings), as course IDs by semester ID.
        /// A semester with no offerings has no entry.
        /// </summary>
        public Dictionary<Guid, HashSet<Guid>> GetOfferings()
        {
            Dictionary<Guid, HashSet<Guid>> offerings = new Dictionary<Guid, HashSet<Guid>>();
            using (SqlConnection connection = Db.GetConnection())
            using (SqlCommand command = new SqlCommand("SELECT course_id, semester_id FROM course_offerings", connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Guid semesterId = reader.GetGuid(1);
                    HashSet<Guid> courses;
                    if (!offerings.TryGetValue(semesterId, out courses))
                    {
                        courses = new HashSet<Guid>();
                        offerings[semesterId] = courses;
                    }
                    courses.Add(reader.GetGuid(0));
                }
            }
            return offerings;
        }

        /// <summary>
        /// Returns the academic records (enrollments) of every student assigned to the adviser.
        /// </summary>
        public List<AdviseeRecordEntry> GetRecordsForAdviser(string adviserId)
        {
            List<AdviseeRecordEntry> records = new List<AdviseeRecordEntry>();
            if (string.IsNullOrWhiteSpace(adviserId))
            {
                return records;
            }
            using (SqlConnection connection = Db.GetConnection())
            using (SqlCommand command = new SqlCommand(
                @"SELECT e.student_id, e.course_id, e.semester_id, e.grade, e.status
                  FROM enrollments e
                  JOIN students s ON s.ID = e.student_id
                  WHERE s.adviser_id = @adviserId", connection))
            {
                command.Parameters.Add("@adviserId", SqlDbType.VarChar, AdviserIdLength).Value = adviserId.Trim();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new AdviseeRecordEntry
                        {
                            StudentId = reader.GetString(0),
                            CourseId = reader.GetGuid(1),
                            SemesterId = reader.GetGuid(2),
                            Grade = reader.IsDBNull(3) ? null : reader.GetString(3),
                            Status = ParseEnrollmentStatus(reader.GetString(4))
                        });
                    }
                }
            }
            return records;
        }

        /// <summary>
        /// Returns every course plan (with its courses) that belongs to one of the given students,
        /// newest submission first.
        /// </summary>
        public List<CoursePlan> GetPlansFor(IEnumerable<Student> students)
        {
            HashSet<string> ids = new HashSet<string>(
                (students ?? Enumerable.Empty<Student>())
                    .Where(s => s != null && !string.IsNullOrWhiteSpace(s.StudentId))
                    .Select(s => s.StudentId.Trim()),
                StringComparer.OrdinalIgnoreCase);
            if (ids.Count == 0)
            {
                return new List<CoursePlan>();
            }
            return new CoursePlanRepository().GetAll()
                .Where(p => p.StudentId != null && ids.Contains(p.StudentId.Trim()))
                .OrderByDescending(p => p.SubmittedAt)
                .ToList();
        }

        /// <summary>
        /// Converts course_prerequisite.type ('PRE' or 'CO') to RequisiteType.
        /// </summary>
        private static RequisiteType ParseRequisiteType(string value)
        {
            switch ((value ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "PRE":
                    return RequisiteType.Prerequisite;
                case "CO":
                    return RequisiteType.Corequisite;
                default:
                    throw new InvalidOperationException("Unknown course_prerequisite.type value: " + value);
            }
        }

        /// <summary>
        /// Converts enrollments.status ('completed', 'pending', 'in-progress', 'failed') to EnrollmentStatus.
        /// </summary>
        private static EnrollmentStatus ParseEnrollmentStatus(string value)
        {
            switch ((value ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "completed":
                    return EnrollmentStatus.Completed;
                case "pending":
                    return EnrollmentStatus.Pending;
                case "in-progress":
                    return EnrollmentStatus.InProgress;
                case "failed":
                    return EnrollmentStatus.Failed;
                default:
                    throw new InvalidOperationException("Unknown enrollments.status value: " + value);
            }
        }
    }
}
