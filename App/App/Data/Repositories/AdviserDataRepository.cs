using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using App.Models;

namespace App.Data.Repositories
{
    /// <summary>
    /// Read-only queries for the adviser screens: advisees, tracks, courses, semesters,
    /// offerings and the advisees' academic records.
    /// </summary>
    public class AdviserDataRepository
    {
        private static DatabaseConnection Db
        {
            get { return DatabaseConnection.GetInstance(); }
        }

        /// <summary>
        /// The students assigned to the adviser, ordered by name.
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
        /// Specialization (track) names by ID.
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
        /// Every course with its prerequisites and corequisites, ordered by code.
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
                                Type = reader.GetString(2).Trim().ToUpperInvariant() == "CO" ? RequisiteType.Corequisite : RequisiteType.Prerequisite
                            });
                        }
                    }
                }
            }
            return courses;
        }

        /// <summary>
        /// Every semester, oldest first.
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
        /// The course IDs offered in each semester, by semester ID (course_offerings).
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
                    if (!offerings.ContainsKey(semesterId))
                    {
                        offerings[semesterId] = new HashSet<Guid>();
                    }
                    offerings[semesterId].Add(reader.GetGuid(0));
                }
            }
            return offerings;
        }

        /// <summary>
        /// The enrollments of the adviser's students, grouped by student ID.
        /// </summary>
        public ILookup<string, AdviseeRecordEntry> GetRecordsByStudent(string adviserId)
        {
            List<AdviseeRecordEntry> records = new List<AdviseeRecordEntry>();
            if (!string.IsNullOrWhiteSpace(adviserId))
            {
                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    @"SELECT e.student_id, e.course_id, e.semester_id, e.grade, e.status
                      FROM enrollments e
                      JOIN students s ON s.ID = e.student_id
                      WHERE s.adviser_id = @adviser", connection))
                {
                    command.Parameters.Add("@adviser", SqlDbType.VarChar, 20).Value = adviserId.Trim();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            records.Add(new AdviseeRecordEntry
                            {
                                StudentId = reader.GetString(0).Trim(),
                                CourseId = reader.GetGuid(1),
                                SemesterId = reader.GetGuid(2),
                                Grade = reader.IsDBNull(3) ? null : reader.GetString(3).Trim(),
                                Status = ToEnrollmentStatus(reader.GetString(4))
                            });
                        }
                    }
                }
            }
            return records.ToLookup(r => r.StudentId, StringComparer.OrdinalIgnoreCase);
        }

        private static EnrollmentStatus ToEnrollmentStatus(string value)
        {
            switch (value.Trim().ToLowerInvariant())
            {
                case "completed":
                    return EnrollmentStatus.Completed;
                case "in-progress":
                    return EnrollmentStatus.InProgress;
                case "failed":
                    return EnrollmentStatus.Failed;
                case "pending":
                    return EnrollmentStatus.Pending;
                default:
                    throw new InvalidOperationException("Unknown enrollments.status value: " + value);
            }
        }
    }
}
