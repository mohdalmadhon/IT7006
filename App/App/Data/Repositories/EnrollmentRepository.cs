using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.Models;

namespace App.Data.Repositories
{
    // Reads and saves enrollments (a student's course attempts)
    public class EnrollmentRepository : RepositoryBase, IRepository<Enrollment>
    {
        private const string SelectEnrollments =
            @"SELECT e.ID, e.student_id, e.grade, e.status,
                     c.ID AS course_id, c.code, c.name, c.specialization,
                     s.ID AS semester_id, s.year, s.semester_number, s.start_date, s.end_date
              FROM enrollments e
              JOIN courses c ON c.ID = e.course_id
              JOIN semesters s ON s.ID = e.semester_id";

        public Enrollment GetById(Guid id)
        {
            return Query("load the enrollment", connection =>
            {
                using (SqlCommand command = new SqlCommand(SelectEnrollments + " WHERE e.ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    List<Enrollment> enrollments = ReadEnrollments(command);
                    return enrollments.Count > 0 ? enrollments[0] : null;
                }
            });
        }

        public List<Enrollment> GetAll()
        {
            return Query("load the enrollments", connection =>
            {
                using (SqlCommand command = new SqlCommand(SelectEnrollments + " ORDER BY s.start_date, c.code", connection))
                {
                    return ReadEnrollments(command);
                }
            });
        }

        public List<Enrollment> GetByStudent(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return new List<Enrollment>();
            }

            return Query("load the academic record", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    SelectEnrollments + " WHERE e.student_id = @student ORDER BY s.start_date, c.code", connection))
                {
                    command.Parameters.Add("@student", SqlDbType.VarChar, 20).Value = studentId;
                    return ReadEnrollments(command);
                }
            });
        }

        // Saves a new enrollment
        public void Add(Enrollment item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
            if (item.Id == Guid.Empty)
            {
                item.Id = Guid.NewGuid();
            }

            Execute("add the enrollment", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    @"INSERT INTO enrollments (ID, course_id, student_id, semester_id, grade, status)
                      VALUES (@id, @course, @student, @semester, @grade, @status)", connection))
                {
                    AddParameters(command, item);
                    command.ExecuteNonQuery();
                }
            });
        }

        // Saves changes to an enrollment
        public void Update(Enrollment item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            Execute("update the enrollment", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    @"UPDATE enrollments
                      SET course_id = @course, student_id = @student, semester_id = @semester, grade = @grade, status = @status
                      WHERE ID = @id", connection))
                {
                    AddParameters(command, item);
                    command.ExecuteNonQuery();
                }
            });
        }

        public void Delete(Guid id)
        {
            Execute("delete the enrollment", connection =>
            {
                using (SqlCommand command = new SqlCommand("DELETE FROM enrollments WHERE ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    command.ExecuteNonQuery();
                }
            });
        }

        public static EnrollmentStatus ParseStatus(string value)
        {
            switch (value)
            {
                case "completed":
                    return EnrollmentStatus.Completed;
                case "in-progress":
                    return EnrollmentStatus.InProgress;
                case "failed":
                    return EnrollmentStatus.Failed;
                default:
                    return EnrollmentStatus.Pending;
            }
        }

        public static string FormatStatus(EnrollmentStatus status)
        {
            switch (status)
            {
                case EnrollmentStatus.Completed:
                    return "completed";
                case EnrollmentStatus.InProgress:
                    return "in-progress";
                case EnrollmentStatus.Failed:
                    return "failed";
                default:
                    return "pending";
            }
        }

        // Reads enrollments from a command's results
        private static List<Enrollment> ReadEnrollments(SqlCommand command)
        {
            List<Enrollment> enrollments = new List<Enrollment>();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    enrollments.Add(new Enrollment
                    {
                        Id = reader.ReadGuid("ID"),
                        StudentId = reader.ReadString("student_id"),
                        Grade = reader.ReadString("grade"),
                        Status = ParseStatus(reader.ReadString("status")),
                        Course = CourseRepository.MapCourse(reader, "course_id", "code", "name", "specialization"),
                        Semester = SemesterRepository.Map(reader, "semester_id")
                    });
                }
            }
            return enrollments;
        }

        private static void AddParameters(SqlCommand command, Enrollment enrollment)
        {
            if (enrollment.Course == null || enrollment.Semester == null)
            {
                throw new ArgumentException("An enrollment needs a course and a semester.");
            }
            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = enrollment.Id;
            command.Parameters.Add("@course", SqlDbType.UniqueIdentifier).Value = enrollment.Course.Id;
            command.Parameters.Add("@student", SqlDbType.VarChar, 20).Value = enrollment.StudentId;
            command.Parameters.Add("@semester", SqlDbType.UniqueIdentifier).Value = enrollment.Semester.Id;
            command.Parameters.Add("@grade", SqlDbType.VarChar, 2).Value = (object)enrollment.Grade ?? DBNull.Value;
            command.Parameters.Add("@status", SqlDbType.VarChar, 15).Value = FormatStatus(enrollment.Status);
        }
    }
}
