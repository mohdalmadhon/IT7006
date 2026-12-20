using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.Models;

namespace App.Data.Repositories
{
    /// <summary>
    /// Reads and saves course plans (course_plan) and the courses in them
    /// (course_plan_items). Shared by the Student Side (submitting and viewing
    /// plans) and the Adviser Side (reviewing plans).
    ///
    /// Every query is parameterised. Writes behave as follows:
    /// - Add and UpdateWithCourses save the plan row and its course rows in one
    ///   transaction, so either all of those changes are saved or none are.
    /// - Update changes only the plan row (status and adviser remarks) and never
    ///   touches the course rows.
    /// - Delete removes the plan's course rows and then the plan row in one transaction.
    ///
    /// The repository does not decide whether a plan must contain courses: a plan is
    /// saved with exactly the courses in CourseIds, which may be empty. Student IDs
    /// are trimmed of leading and trailing whitespace before they are saved or searched.
    /// </summary>
    public class CoursePlanRepository : IRepository<CoursePlan>
    {
        /// <summary>Longest value allowed in course_plan.student_id.</summary>
        private const int StudentIdLength = 20;

        /// <summary>Longest value allowed in students.adviser_id (advisers.ID).</summary>
        private const int AdviserIdLength = 20;

        /// <summary>Longest value allowed in course_plan.adviser_remarks.</summary>
        private const int RemarksLength = 500;

        /// <summary>
        /// How many plan IDs are sent in one course_plan_items query. SQL Server allows
        /// at most 2,100 parameters per command, so larger lists are loaded in batches.
        /// </summary>
        private const int CourseLoadBatchSize = 1000;

        private const string SelectPlans =
            @"SELECT cp.ID, cp.semester_id, cp.student_id, cp.status, cp.adviser_remarks, cp.submitted_at
              FROM course_plan cp";

        private static DatabaseConnection Db
        {
            get { return DatabaseConnection.GetInstance(); }
        }

        /// <summary>
        /// Returns the plan with the given ID, including its courses, or null if it does not exist.
        /// </summary>
        public CoursePlan GetById(Guid id)
        {
            using (SqlConnection connection = Db.GetConnection())
            {
                List<CoursePlan> plans;
                using (SqlCommand command = new SqlCommand(SelectPlans + " WHERE cp.ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    plans = ReadPlans(command);
                }
                LoadCourses(connection, plans);
                return plans.Count > 0 ? plans[0] : null;
            }
        }

        /// <summary>
        /// Returns every plan, including its courses, oldest submission first.
        /// </summary>
        public List<CoursePlan> GetAll()
        {
            using (SqlConnection connection = Db.GetConnection())
            {
                List<CoursePlan> plans;
                using (SqlCommand command = new SqlCommand(SelectPlans + " ORDER BY cp.submitted_at", connection))
                {
                    plans = ReadPlans(command);
                }
                LoadCourses(connection, plans);
                return plans;
            }
        }

        /// <summary>
        /// Returns all plans of one student (students.ID), including their courses,
        /// newest submission first.
        /// </summary>
        public List<CoursePlan> GetByStudent(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
            {
                return new List<CoursePlan>();
            }

            using (SqlConnection connection = Db.GetConnection())
            {
                List<CoursePlan> plans;
                using (SqlCommand command = new SqlCommand(
                    SelectPlans + " WHERE cp.student_id = @studentId ORDER BY cp.submitted_at DESC", connection))
                {
                    command.Parameters.Add("@studentId", SqlDbType.VarChar, StudentIdLength).Value = studentId.Trim();
                    plans = ReadPlans(command);
                }
                LoadCourses(connection, plans);
                return plans;
            }
        }

        /// <summary>
        /// Returns the plans of an adviser's advisees (students.adviser_id = advisers.ID)
        /// that have no decision stored yet (course_plan.status IS NULL), including their
        /// courses, oldest submission first.
        /// </summary>
        public List<CoursePlan> GetPendingByAdviser(string adviserId)
        {
            if (string.IsNullOrWhiteSpace(adviserId))
            {
                return new List<CoursePlan>();
            }

            using (SqlConnection connection = Db.GetConnection())
            {
                List<CoursePlan> plans;
                using (SqlCommand command = new SqlCommand(
                    SelectPlans + @"
                      JOIN students s ON s.ID = cp.student_id
                      WHERE s.adviser_id = @adviserId AND cp.status IS NULL
                      ORDER BY cp.submitted_at", connection))
                {
                    command.Parameters.Add("@adviserId", SqlDbType.VarChar, AdviserIdLength).Value = adviserId.Trim();
                    plans = ReadPlans(command);
                }
                LoadCourses(connection, plans);
                return plans;
            }
        }

        /// <summary>
        /// Saves a new plan and its courses in one transaction. item.StudentId is trimmed
        /// of leading and trailing whitespace, and the trimmed value is both saved and kept
        /// in the model. An empty Id is replaced with a new GUID. submitted_at is not sent:
        /// SQL Server fills it with its SYSDATETIME() default, and the saved value is copied
        /// into item.SubmittedAt.
        /// </summary>
        public void Add(CoursePlan item)
        {
            ValidateForAdd(item);
            item.StudentId = item.StudentId.Trim();
            if (item.Id == Guid.Empty)
            {
                item.Id = Guid.NewGuid();
            }

            DateTime submittedAt;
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
                    command.Parameters.Add("@student", SqlDbType.VarChar, StudentIdLength).Value = item.StudentId;
                    AddDecisionParameters(command, item);
                    submittedAt = (DateTime)command.ExecuteScalar();
                }

                InsertCourses(connection, transaction, item);
                transaction.Commit();
            }

            item.SubmittedAt = submittedAt;
        }

        /// <summary>
        /// Saves only the plan's decision: course_plan.status and course_plan.adviser_remarks.
        /// The plan's courses (course_plan_items) are never deleted, inserted or changed,
        /// even if item.CourseIds is empty or out of date. student_id, semester_id and
        /// submitted_at are not changed either.
        ///
        /// Both values are written from the object (a null status or null remarks are
        /// saved as NULL), so load the plan with GetById before changing and saving it.
        /// item.StudentId is not used and may be empty, because student_id is not changed.
        /// </summary>
        /// <exception cref="InvalidOperationException">No plan with item.Id exists.</exception>
        public void Update(CoursePlan item)
        {
            ValidateForUpdate(item);

            using (SqlConnection connection = Db.GetConnection())
            {
                UpdateDecision(connection, null, item);
            }
        }

        /// <summary>
        /// Saves the plan's decision (status and adviser remarks) and replaces its course
        /// list with item.CourseIds, all in one transaction. Use this only when the course
        /// list itself is being changed; to save just the decision or remarks, use Update.
        ///
        /// The stored courses are replaced with item.CourseIds exactly as given, so load
        /// the plan with GetById first and change the list with AddCourse / RemoveCourse.
        /// This method does not check whether the list is empty: whether an empty course
        /// list is allowed has not been agreed yet, so the caller is responsible for that
        /// check. student_id, semester_id and submitted_at are not changed, so
        /// item.StudentId is not used and may be empty.
        /// </summary>
        /// <exception cref="InvalidOperationException">No plan with item.Id exists.</exception>
        public void UpdateWithCourses(CoursePlan item)
        {
            ValidateForUpdate(item);

            using (SqlConnection connection = Db.GetConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                UpdateDecision(connection, transaction, item);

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

        /// <summary>
        /// Deletes a plan and its courses in one transaction. The courses are deleted
        /// first because course_plan_items references course_plan.
        /// </summary>
        public void Delete(Guid id)
        {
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

        /// <summary>
        /// Checks a new plan before Add: everything ValidateForUpdate checks, plus a
        /// student ID, which course_plan.student_id requires (NOT NULL). The student ID
        /// length is checked after trimming, because Add saves the trimmed value.
        /// </summary>
        private static void ValidateForAdd(CoursePlan item)
        {
            ValidateForUpdate(item);
            if (string.IsNullOrWhiteSpace(item.StudentId))
            {
                throw new ArgumentException("The plan must have a student ID.", nameof(item));
            }
            if (item.StudentId.Trim().Length > StudentIdLength)
            {
                throw new ArgumentException("Student ID can be at most " + StudentIdLength + " characters.", nameof(item));
            }
        }

        /// <summary>
        /// Checks a plan before Update or UpdateWithCourses: the object must not be null,
        /// and the adviser remarks must fit their column. The student ID is not checked,
        /// because these methods never write student_id.
        /// </summary>
        private static void ValidateForUpdate(CoursePlan item)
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

        /// <summary>
        /// Adds the @status and @remarks parameters. A null status or null remarks are saved as NULL.
        /// </summary>
        private static void AddDecisionParameters(SqlCommand command, CoursePlan item)
        {
            command.Parameters.Add("@status", SqlDbType.VarChar, 15).Value = (object)ToDbStatus(item.Status) ?? DBNull.Value;
            command.Parameters.Add("@remarks", SqlDbType.VarChar, RemarksLength).Value = (object)item.AdviserRemarks ?? DBNull.Value;
        }

        /// <summary>
        /// Updates course_plan.status and course_plan.adviser_remarks for item.Id.
        /// Runs inside the given transaction, or on its own when transaction is null.
        /// </summary>
        /// <exception cref="InvalidOperationException">No plan with item.Id exists.</exception>
        private static void UpdateDecision(SqlConnection connection, SqlTransaction transaction, CoursePlan item)
        {
            using (SqlCommand command = new SqlCommand(
                @"UPDATE course_plan
                  SET status = @status, adviser_remarks = @remarks
                  WHERE ID = @id", connection, transaction))
            {
                command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = item.Id;
                AddDecisionParameters(command, item);
                if (command.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("Course plan " + item.Id + " was not found.");
                }
            }
        }

        /// <summary>
        /// Inserts one course_plan_items row for each course in the plan.
        /// </summary>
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

        /// <summary>
        /// Runs a course_plan query and maps every row. The reader is closed before
        /// returning, so the same connection can then be used to load the courses.
        /// </summary>
        private static List<CoursePlan> ReadPlans(SqlCommand command)
        {
            List<CoursePlan> plans = new List<CoursePlan>();
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    plans.Add(Map(reader));
                }
            }
            return plans;
        }

        /// <summary>
        /// Loads the course IDs of the given plans and adds them to the matching plan.
        /// Uses one query per batch of plans (one parameter per plan ID) instead of
        /// one query per plan.
        /// </summary>
        private static void LoadCourses(SqlConnection connection, List<CoursePlan> plans)
        {
            Dictionary<Guid, CoursePlan> byId = new Dictionary<Guid, CoursePlan>();
            foreach (CoursePlan plan in plans)
            {
                byId[plan.Id] = plan;
            }

            for (int start = 0; start < plans.Count; start += CourseLoadBatchSize)
            {
                int count = Math.Min(CourseLoadBatchSize, plans.Count - start);
                using (SqlCommand command = new SqlCommand())
                {
                    command.Connection = connection;
                    List<string> names = new List<string>();
                    for (int i = 0; i < count; i++)
                    {
                        string name = "@p" + i;
                        names.Add(name);
                        command.Parameters.Add(name, SqlDbType.UniqueIdentifier).Value = plans[start + i].Id;
                    }
                    command.CommandText = "SELECT plan_id, course_id FROM course_plan_items WHERE plan_id IN ("
                        + string.Join(", ", names) + ")";

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            byId[reader.GetGuid(0)].AddCourse(reader.GetGuid(1));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Maps the current reader row (columns from SelectPlans) to a CoursePlan without its courses.
        /// </summary>
        private static CoursePlan Map(SqlDataReader reader)
        {
            int remarks = reader.GetOrdinal("adviser_remarks");
            int status = reader.GetOrdinal("status");
            return new CoursePlan
            {
                Id = reader.GetGuid(reader.GetOrdinal("ID")),
                SemesterId = reader.GetGuid(reader.GetOrdinal("semester_id")),
                StudentId = reader.GetString(reader.GetOrdinal("student_id")),
                Status = reader.IsDBNull(status) ? (PlanStatus?)null : FromDbStatus(reader.GetString(status)),
                AdviserRemarks = reader.IsDBNull(remarks) ? null : reader.GetString(remarks),
                SubmittedAt = reader.GetDateTime(reader.GetOrdinal("submitted_at"))
            };
        }

        /// <summary>
        /// Converts a PlanStatus to the value stored in course_plan.status
        /// ('approved' or 'declined'), or null for no decision.
        /// </summary>
        private static string ToDbStatus(PlanStatus? status)
        {
            if (status == null)
            {
                return null;
            }
            switch (status.Value)
            {
                case PlanStatus.Approved:
                    return "approved";
                case PlanStatus.Declined:
                    return "declined";
                default:
                    throw new ArgumentOutOfRangeException(nameof(status), "Unknown plan status: " + status);
            }
        }

        /// <summary>
        /// Converts a course_plan.status value to a PlanStatus. The table's CHECK
        /// constraint only allows 'approved' and 'declined'.
        /// </summary>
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
