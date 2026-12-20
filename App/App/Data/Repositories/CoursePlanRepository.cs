using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using App.Models;

namespace App.Data.Repositories
{
    /// <summary>
    /// Reads and saves course plans and the courses in them.
    /// </summary>
    public class CoursePlanRepository : RepositoryBase, IRepository<CoursePlan>
    {
        private const string SelectPlans =
            @"SELECT p.ID, p.status, p.adviser_remarks, p.submitted_at,
                     st.ID AS student_id, st.specializations_id, st.adviser_id,
                     u.ID AS user_id, u.first_name, u.last_name, u.email,
                     s.ID AS semester_id, s.year, s.semester_number, s.start_date, s.end_date
              FROM course_plan p
              JOIN students st ON st.ID = p.student_id
              JOIN users u ON u.ID = st.user_id
              JOIN semesters s ON s.ID = p.semester_id";

        /// <summary>
        /// Returns the plan with the given ID, with its courses.
        /// </summary>
        public CoursePlan GetById(Guid id)
        {
            return Query("load the course plan", connection =>
            {
                using (SqlCommand command = new SqlCommand(SelectPlans + " WHERE p.ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    List<CoursePlan> plans = ReadPlans(connection, command);
                    return plans.FirstOrDefault();
                }
            });
        }

        /// <summary>
        /// Returns every plan.
        /// </summary>
        public List<CoursePlan> GetAll()
        {
            return Query("load the course plans", connection =>
            {
                using (SqlCommand command = new SqlCommand(SelectPlans + " ORDER BY p.submitted_at DESC", connection))
                {
                    return ReadPlans(connection, command);
                }
            });
        }

        /// <summary>
        /// Returns a student's plans, newest first.
        /// </summary>
        public List<CoursePlan> GetByStudent(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return new List<CoursePlan>();
            }

            return Query("load your course plans", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    SelectPlans + " WHERE p.student_id = @student ORDER BY s.start_date DESC, p.submitted_at DESC", connection))
                {
                    command.Parameters.Add("@student", SqlDbType.VarChar, 20).Value = studentId;
                    return ReadPlans(connection, command);
                }
            });
        }

        /// <summary>
        /// Returns plans from the adviser's advisees that have no decision yet.
        /// </summary>
        public List<CoursePlan> GetPendingByAdviser(string adviserId)
        {
            if (string.IsNullOrWhiteSpace(adviserId))
            {
                return new List<CoursePlan>();
            }

            return Query("load the plans waiting for review", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    SelectPlans + " WHERE p.status IS NULL AND st.adviser_id = @adviser ORDER BY p.submitted_at", connection))
                {
                    command.Parameters.Add("@adviser", SqlDbType.VarChar, 20).Value = adviserId;
                    return ReadPlans(connection, command);
                }
            });
        }

        /// <summary>
        /// Returns every plan from the adviser's advisees.
        /// </summary>
        public List<CoursePlan> GetByAdviser(string adviserId)
        {
            if (string.IsNullOrWhiteSpace(adviserId))
            {
                return new List<CoursePlan>();
            }

            return Query("load your advisees' plans", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    SelectPlans + " WHERE st.adviser_id = @adviser ORDER BY p.submitted_at DESC", connection))
                {
                    command.Parameters.Add("@adviser", SqlDbType.VarChar, 20).Value = adviserId;
                    return ReadPlans(connection, command);
                }
            });
        }

        /// <summary>
        /// Creates or replaces the student's plan for a semester in one transaction.
        /// </summary>
        public CoursePlan Submit(Student student, Semester semester, IEnumerable<Course> courses)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }
            if (semester == null)
            {
                throw new ArgumentNullException(nameof(semester));
            }

            CoursePlan plan = new CoursePlan
            {
                Student = student,
                Semester = semester,
                SubmittedAt = DateTime.Now
            };
            foreach (Course course in courses ?? Enumerable.Empty<Course>())
            {
                plan.AddCourse(course);
            }

            // Everything runs in one transaction, so a plan is never saved without its courses.
            Execute("submit the course plan", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    object existing;
                    using (SqlCommand command = new SqlCommand(
                        "SELECT TOP 1 ID FROM course_plan WHERE student_id = @student AND semester_id = @semester ORDER BY submitted_at DESC",
                        connection, transaction))
                    {
                        command.Parameters.Add("@student", SqlDbType.VarChar, 20).Value = student.StudentId;
                        command.Parameters.Add("@semester", SqlDbType.UniqueIdentifier).Value = semester.Id;
                        existing = command.ExecuteScalar();
                    }

                    // Resubmitting replaces the student's earlier plan for the semester and clears the old decision.
                    if (existing is Guid)
                    {
                        plan.Id = (Guid)existing;
                        using (SqlCommand command = new SqlCommand(
                            @"UPDATE course_plan SET status = NULL, adviser_remarks = NULL, submitted_at = @submitted WHERE ID = @id;
                              DELETE FROM course_plan_items WHERE plan_id = @id;", connection, transaction))
                        {
                            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = plan.Id;
                            command.Parameters.Add("@submitted", SqlDbType.DateTime2).Value = plan.SubmittedAt;
                            command.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        plan.Id = Guid.NewGuid();
                        using (SqlCommand command = new SqlCommand(
                            @"INSERT INTO course_plan (ID, semester_id, student_id, status, adviser_remarks, submitted_at)
                              VALUES (@id, @semester, @student, NULL, NULL, @submitted)", connection, transaction))
                        {
                            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = plan.Id;
                            command.Parameters.Add("@semester", SqlDbType.UniqueIdentifier).Value = semester.Id;
                            command.Parameters.Add("@student", SqlDbType.VarChar, 20).Value = student.StudentId;
                            command.Parameters.Add("@submitted", SqlDbType.DateTime2).Value = plan.SubmittedAt;
                            command.ExecuteNonQuery();
                        }
                    }

                    // Save the chosen courses, then commit everything together.
                    WriteItems(connection, transaction, plan);
                    transaction.Commit();
                }
            });
            return plan;
        }

        /// <summary>
        /// Saves a new plan and its courses.
        /// </summary>
        public void Add(CoursePlan item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
            if (item.Student == null || item.Semester == null)
            {
                throw new ArgumentException("A course plan needs a student and a semester.");
            }
            if (item.Id == Guid.Empty)
            {
                item.Id = Guid.NewGuid();
            }
            if (item.SubmittedAt == DateTime.MinValue)
            {
                item.SubmittedAt = DateTime.Now;
            }

            Execute("submit the course plan", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand command = new SqlCommand(
                        @"INSERT INTO course_plan (ID, semester_id, student_id, status, adviser_remarks, submitted_at)
                          VALUES (@id, @semester, @student, @status, @remarks, @submitted)", connection, transaction))
                    {
                        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = item.Id;
                        command.Parameters.Add("@semester", SqlDbType.UniqueIdentifier).Value = item.Semester.Id;
                        command.Parameters.Add("@student", SqlDbType.VarChar, 20).Value = item.Student.StudentId;
                        command.Parameters.Add("@status", SqlDbType.VarChar, 15).Value = FormatStatus(item.Status);
                        command.Parameters.Add("@remarks", SqlDbType.VarChar, 500).Value = (object)item.AdviserRemarks ?? DBNull.Value;
                        command.Parameters.Add("@submitted", SqlDbType.DateTime2).Value = item.SubmittedAt;
                        command.ExecuteNonQuery();
                    }
                    WriteItems(connection, transaction, item);
                    transaction.Commit();
                }
            });
        }

        /// <summary>
        /// Saves a plan's status, remarks and courses.
        /// </summary>
        public void Update(CoursePlan item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            Execute("save the course plan", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand command = new SqlCommand(
                        @"UPDATE course_plan SET status = @status, adviser_remarks = @remarks WHERE ID = @id;
                          DELETE FROM course_plan_items WHERE plan_id = @id;", connection, transaction))
                    {
                        command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = item.Id;
                        command.Parameters.Add("@status", SqlDbType.VarChar, 15).Value = FormatStatus(item.Status);
                        command.Parameters.Add("@remarks", SqlDbType.VarChar, 500).Value = (object)item.AdviserRemarks ?? DBNull.Value;
                        command.ExecuteNonQuery();
                    }
                    WriteItems(connection, transaction, item);
                    transaction.Commit();
                }
            });
        }

        /// <summary>
        /// Deletes a plan and its courses.
        /// </summary>
        public void Delete(Guid id)
        {
            Execute("delete the course plan", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                using (SqlCommand command = new SqlCommand(
                    @"DELETE FROM course_plan_items WHERE plan_id = @id;
                      DELETE FROM course_plan WHERE ID = @id;", connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    command.ExecuteNonQuery();
                    transaction.Commit();
                }
            });
        }

        /// <summary>
        /// Turns the status column into a plan status. NULL means pending.
        /// </summary>
        public static PlanStatus? ParseStatus(string value)
        {
            if (value == "approved")
            {
                return PlanStatus.Approved;
            }
            if (value == "declined")
            {
                return PlanStatus.Declined;
            }
            return null;
        }

        /// <summary>
        /// Turns a plan status into the value stored in the database.
        /// </summary>
        public static object FormatStatus(PlanStatus? status)
        {
            if (status == PlanStatus.Approved)
            {
                return "approved";
            }
            if (status == PlanStatus.Declined)
            {
                return "declined";
            }
            return DBNull.Value;
        }

        /// <summary>
        /// Reads plans from a command's results.
        /// </summary>
        private static List<CoursePlan> ReadPlans(SqlConnection connection, SqlCommand command)
        {
            List<CoursePlan> plans = new List<CoursePlan>();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    plans.Add(new CoursePlan
                    {
                        Id = reader.ReadGuid("ID"),
                        Status = ParseStatus(reader.ReadString("status")),
                        AdviserRemarks = reader.ReadString("adviser_remarks"),
                        SubmittedAt = reader.ReadDate("submitted_at"),
                        Student = new Student
                        {
                            Id = reader.ReadGuid("user_id"),
                            StudentId = reader.ReadString("student_id"),
                            FirstName = reader.ReadString("first_name"),
                            LastName = reader.ReadString("last_name"),
                            Email = reader.ReadString("email"),
                            SpecializationId = reader.ReadGuid("specializations_id"),
                            AdviserId = reader.ReadString("adviser_id")
                        },
                        Semester = SemesterRepository.Map(reader, "semester_id")
                    });
                }
            }
            LoadCourses(connection, plans);
            return plans;
        }

        /// <summary>
        /// Loads the courses for each plan.
        /// </summary>
        private static void LoadCourses(SqlConnection connection, List<CoursePlan> plans)
        {
            if (plans.Count == 0)
            {
                return;
            }

            Dictionary<Guid, CoursePlan> byId = plans.ToDictionary(p => p.Id);
            using (SqlCommand command = new SqlCommand(
                @"SELECT i.plan_id, c.ID, c.code, c.name, c.specialization
                  FROM course_plan_items i
                  JOIN courses c ON c.ID = i.course_id
                  ORDER BY c.code", connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    CoursePlan plan;
                    if (byId.TryGetValue(reader.ReadGuid("plan_id"), out plan))
                    {
                        plan.Courses.Add(CourseRepository.MapCourse(reader, "ID", "code", "name", "specialization"));
                    }
                }
            }
        }

        /// <summary>
        /// Replaces the courses saved for a plan.
        /// </summary>
        private static void WriteItems(SqlConnection connection, SqlTransaction transaction, CoursePlan plan)
        {
            foreach (Course course in plan.Courses)
            {
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO course_plan_items (plan_id, course_id) VALUES (@plan, @course)", connection, transaction))
                {
                    command.Parameters.Add("@plan", SqlDbType.UniqueIdentifier).Value = plan.Id;
                    command.Parameters.Add("@course", SqlDbType.UniqueIdentifier).Value = course.Id;
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
