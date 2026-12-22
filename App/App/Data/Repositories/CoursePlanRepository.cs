using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.Models;

namespace App.Data.Repositories
{
    /// <summary>
    /// Reads and saves course plans (course_plan) together with their courses (course_plan_items).
    /// </summary>
    public class CoursePlanRepository : IRepository<CoursePlan>
    {
        private const int IdLength = 20;
        private const int RemarksLength = 500;

        // one row per plan course, so a plan with no courses still comes back once (course_id is NULL)
        private const string SelectPlans =
            @"SELECT cp.ID, cp.semester_id, cp.student_id, cp.status, cp.adviser_remarks, cp.submitted_at, i.course_id
              FROM course_plan cp
              LEFT JOIN course_plan_items i ON i.plan_id = cp.ID";

        private static DatabaseConnection Db
        {
            get { return DatabaseConnection.GetInstance(); }
        }

        public CoursePlan GetById(Guid id)
        {
            using (SqlConnection connection = Db.GetConnection())
            using (SqlCommand command = new SqlCommand(SelectPlans + " WHERE cp.ID = @id", connection))
            {
                command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                List<CoursePlan> plans = ReadPlans(command);
                return plans.Count > 0 ? plans[0] : null;
            }
        }

        public List<CoursePlan> GetAll()
        {
            using (SqlConnection connection = Db.GetConnection())
            using (SqlCommand command = new SqlCommand(SelectPlans + " ORDER BY cp.submitted_at", connection))
            {
                return ReadPlans(command);
            }
        }

        /// <summary>
        /// All plans of one student, newest first.
        /// </summary>
        public List<CoursePlan> GetByStudent(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return new List<CoursePlan>();
            }
            using (SqlConnection connection = Db.GetConnection())
            using (SqlCommand command = new SqlCommand(
                SelectPlans + " WHERE cp.student_id = @student ORDER BY cp.submitted_at DESC", connection))
            {
                command.Parameters.Add("@student", SqlDbType.VarChar, IdLength).Value = studentId.Trim();
                return ReadPlans(command);
            }
        }

        /// <summary>
        /// All plans of the adviser's advisees, oldest first.
        /// </summary>
        public List<CoursePlan> GetByAdviser(string adviserId)
        {
            return ReadAdviserPlans(adviserId, false);
        }

        /// <summary>
        /// Plans of the adviser's advisees that are still waiting for a decision, oldest first.
        /// </summary>
        public List<CoursePlan> GetPendingByAdviser(string adviserId)
        {
            return ReadAdviserPlans(adviserId, true);
        }

        /// <summary>
        /// Saves a new plan and its courses in one transaction. submitted_at is set by SQL Server.
        /// </summary>
        public void Add(CoursePlan item)
        {
            CheckRemarks(item);
            if (string.IsNullOrWhiteSpace(item.StudentId) || item.StudentId.Trim().Length > IdLength)
            {
                throw new ArgumentException("The plan needs a student ID of up to " + IdLength + " characters.", nameof(item));
            }
            item.StudentId = item.StudentId.Trim();
            if (item.Id == Guid.Empty)
            {
                item.Id = Guid.NewGuid();
            }

            using (SqlConnection connection = Db.GetConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                using (SqlCommand command = new SqlCommand(
                    @"INSERT INTO course_plan (ID, semester_id, student_id, status, adviser_remarks)
                      OUTPUT INSERTED.submitted_at
                      VALUES (@id, @semester, @student, @status, @remarks)", connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = item.Id;
                    command.Parameters.Add("@semester", SqlDbType.UniqueIdentifier).Value = item.SemesterId;
                    command.Parameters.Add("@student", SqlDbType.VarChar, IdLength).Value = item.StudentId;
                    AddDecisionParameters(command, item);
                    item.SubmittedAt = (DateTime)command.ExecuteScalar();
                }
                InsertCourses(connection, transaction, item);
                transaction.Commit();
            }
        }

        /// <summary>
        /// Saves the adviser's decision (status and remarks) on a plan that is still pending.
        /// The plan's courses are not changed.
        /// </summary>
        public void Update(CoursePlan item)
        {
            CheckRemarks(item);
            using (SqlConnection connection = Db.GetConnection())
            {
                SaveDecision(connection, null, item);
            }
        }

        /// <summary>
        /// Saves the decision on a pending plan and replaces its courses with item.CourseIds,
        /// in one transaction. Used when the adviser modifies a plan.
        /// </summary>
        public void UpdateWithCourses(CoursePlan item)
        {
            CheckRemarks(item);
            using (SqlConnection connection = Db.GetConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                SaveDecision(connection, transaction, item);
                using (SqlCommand command = new SqlCommand(
                    "DELETE FROM course_plan_items WHERE plan_id = @id", connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = item.Id;
                    command.ExecuteNonQuery();
                }
                InsertCourses(connection, transaction, item);
                transaction.Commit();
            }
        }

        public void Delete(Guid id)
        {
            // the items go first because course_plan_items references course_plan
            using (SqlConnection connection = Db.GetConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            using (SqlCommand command = new SqlCommand(
                @"DELETE FROM course_plan_items WHERE plan_id = @id;
                  DELETE FROM course_plan WHERE ID = @id;", connection, transaction))
            {
                command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                command.ExecuteNonQuery();
                transaction.Commit();
            }
        }

        private List<CoursePlan> ReadAdviserPlans(string adviserId, bool pendingOnly)
        {
            if (string.IsNullOrWhiteSpace(adviserId))
            {
                return new List<CoursePlan>();
            }
            using (SqlConnection connection = Db.GetConnection())
            using (SqlCommand command = new SqlCommand(
                SelectPlans + @"
                  JOIN students s ON s.ID = cp.student_id
                  WHERE s.adviser_id = @adviser" + (pendingOnly ? " AND cp.status IS NULL" : string.Empty) + @"
                  ORDER BY cp.submitted_at", connection))
            {
                command.Parameters.Add("@adviser", SqlDbType.VarChar, IdLength).Value = adviserId.Trim();
                return ReadPlans(command);
            }
        }

        private static void CheckRemarks(CoursePlan item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
            if (item.AdviserRemarks != null && item.AdviserRemarks.Length > RemarksLength)
            {
                throw new ArgumentException("Adviser remarks can be at most " + RemarksLength + " characters.", nameof(item));
            }
        }

        private static void AddDecisionParameters(SqlCommand command, CoursePlan item)
        {
            command.Parameters.Add("@status", SqlDbType.VarChar, 15).Value = (object)ToDbStatus(item.Status) ?? DBNull.Value;
            command.Parameters.Add("@remarks", SqlDbType.VarChar, RemarksLength).Value = (object)item.AdviserRemarks ?? DBNull.Value;
        }

        private static void SaveDecision(SqlConnection connection, SqlTransaction transaction, CoursePlan item)
        {
            // "status IS NULL" stops a second decision from overwriting one that was saved in the meantime
            using (SqlCommand command = new SqlCommand(
                @"UPDATE course_plan SET status = @status, adviser_remarks = @remarks
                  WHERE ID = @id AND status IS NULL", connection, transaction))
            {
                command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = item.Id;
                AddDecisionParameters(command, item);
                if (command.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("The plan no longer exists or has already been decided.");
                }
            }
        }

        private static void InsertCourses(SqlConnection connection, SqlTransaction transaction, CoursePlan item)
        {
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO course_plan_items (plan_id, course_id) VALUES (@plan, @course)", connection, transaction))
            {
                command.Parameters.Add("@plan", SqlDbType.UniqueIdentifier).Value = item.Id;
                SqlParameter course = command.Parameters.Add("@course", SqlDbType.UniqueIdentifier);
                foreach (Guid courseId in item.CourseIds)
                {
                    course.Value = courseId;
                    command.ExecuteNonQuery();
                }
            }
        }

        // groups the joined rows back into plans, keeping the order of the query
        private static List<CoursePlan> ReadPlans(SqlCommand command)
        {
            List<CoursePlan> plans = new List<CoursePlan>();
            Dictionary<Guid, CoursePlan> byId = new Dictionary<Guid, CoursePlan>();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Guid id = reader.GetGuid(0);
                    CoursePlan plan;
                    if (!byId.TryGetValue(id, out plan))
                    {
                        plan = new CoursePlan
                        {
                            Id = id,
                            SemesterId = reader.GetGuid(1),
                            StudentId = reader.GetString(2),
                            Status = reader.IsDBNull(3) ? (PlanStatus?)null : FromDbStatus(reader.GetString(3)),
                            AdviserRemarks = reader.IsDBNull(4) ? null : reader.GetString(4),
                            SubmittedAt = reader.GetDateTime(5)
                        };
                        byId[id] = plan;
                        plans.Add(plan);
                    }
                    if (!reader.IsDBNull(6))
                    {
                        plan.AddCourse(reader.GetGuid(6));
                    }
                }
            }
            return plans;
        }

        private static string ToDbStatus(PlanStatus? status)
        {
            if (status == null)
            {
                return null;
            }
            return status == PlanStatus.Approved ? "approved" : "declined";
        }

        private static PlanStatus FromDbStatus(string value)
        {
            switch (value)
            {
                case "approved":
                    return PlanStatus.Approved;
                case "declined":
                    return PlanStatus.Declined;
                default:
                    throw new InvalidOperationException("Unknown course_plan.status value: " + value);
            }
        }
    }
}
