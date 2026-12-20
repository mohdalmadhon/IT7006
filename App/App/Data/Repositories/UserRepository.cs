using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using App.Models;
using App.Services;

namespace App.Data.Repositories
{
    /// <summary>
    /// Reads and saves users. Each row goes through UserFactory to become the right subclass.
    /// </summary>
    public class UserRepository : RepositoryBase, IUserRepository
    {
        private const string SelectUsers =
            @"SELECT u.ID, u.first_name, u.last_name, u.email, u.phone, u.DOB, u.password, u.user_type_id,
                     s.ID AS student_id, s.specializations_id, s.adviser_id AS student_adviser_id,
                     a.ID AS adviser_id, a.department_id
              FROM users u
              LEFT JOIN students s ON s.user_id = u.ID
              LEFT JOIN advisers a ON a.user_id = u.ID";

        /// <summary>
        /// Returns the user with the given ID.
        /// </summary>
        public User GetById(Guid id)
        {
            return Query("load the user", connection =>
            {
                using (SqlCommand command = new SqlCommand(SelectUsers + " WHERE u.ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    return ReadOne(command);
                }
            });
        }

        /// <summary>
        /// Returns the user with the given email, or null.
        /// </summary>
        public User GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            return Query("look up the email address", connection =>
            {
                using (SqlCommand command = new SqlCommand(SelectUsers + " WHERE u.email = @email", connection))
                {
                    command.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = email.Trim();
                    return ReadOne(command);
                }
            });
        }

        /// <summary>
        /// Returns the students assigned to an adviser.
        /// </summary>
        public List<Student> GetStudentsByAdviser(string adviserId)
        {
            if (string.IsNullOrWhiteSpace(adviserId))
            {
                return new List<Student>();
            }

            return Query("load the advisees", connection =>
            {
                List<Student> students = new List<Student>();
                using (SqlCommand command = new SqlCommand(
                    SelectUsers + " WHERE s.adviser_id = @adviser ORDER BY u.first_name, u.last_name", connection))
                {
                    command.Parameters.Add("@adviser", SqlDbType.VarChar, 20).Value = adviserId;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student student = Map(reader) as Student;
                            if (student != null)
                            {
                                students.Add(student);
                            }
                        }
                    }
                }
                return students;
            });
        }

        /// <summary>
        /// Returns every user.
        /// </summary>
        public List<User> GetAll()
        {
            return Query("load the users", connection =>
            {
                List<User> users = new List<User>();
                using (SqlCommand command = new SqlCommand(SelectUsers + " ORDER BY u.first_name, u.last_name", connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(Map(reader));
                    }
                }
                return users;
            });
        }

        /// <summary>
        /// Assigns the given students to an adviser in one transaction.
        /// </summary>
        public void AssignAdviser(IEnumerable<string> studentIds, string adviserId)
        {
            if (string.IsNullOrWhiteSpace(adviserId))
            {
                throw new ArgumentException("Choose an adviser.", nameof(adviserId));
            }
            List<string> ids = (studentIds ?? Enumerable.Empty<string>())
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct()
                .ToList();

            Execute("assign the advisees", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    foreach (string id in ids)
                    {
                        using (SqlCommand command = new SqlCommand(
                            "UPDATE students SET adviser_id = @adviser WHERE ID = @student", connection, transaction))
                        {
                            command.Parameters.Add("@adviser", SqlDbType.VarChar, 20).Value = adviserId;
                            command.Parameters.Add("@student", SqlDbType.VarChar, 20).Value = id;
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                }
            });
        }

        /// <summary>
        /// Saves a new user and their student or adviser row in one transaction.
        /// </summary>
        public void Add(User item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
            if (item.Id == Guid.Empty)
            {
                item.Id = Guid.NewGuid();
            }

            Execute("add the user", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand command = new SqlCommand(
                        @"INSERT INTO users (ID, first_name, last_name, email, phone, DOB, password, user_type_id)
                          VALUES (@id, @first, @last, @email, @phone, @dob, @password, @type)", connection, transaction))
                    {
                        AddUserParameters(command, item);
                        command.ExecuteNonQuery();
                    }

                    // Save the role-specific row: students and advisers each have their own table.
                    Student student = item as Student;
                    if (student != null)
                    {
                        using (SqlCommand command = new SqlCommand(
                            @"INSERT INTO students (ID, user_id, specializations_id, adviser_id)
                              VALUES (@studentId, @id, @specialization, @adviser)", connection, transaction))
                        {
                            command.Parameters.Add("@studentId", SqlDbType.VarChar, 20).Value = student.StudentId;
                            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = student.Id;
                            command.Parameters.Add("@specialization", SqlDbType.UniqueIdentifier).Value = student.SpecializationId;
                            command.Parameters.Add("@adviser", SqlDbType.VarChar, 20).Value = (object)student.AdviserId ?? DBNull.Value;
                            command.ExecuteNonQuery();
                        }
                    }

                    Adviser adviser = item as Adviser;
                    if (adviser != null)
                    {
                        using (SqlCommand command = new SqlCommand(
                            @"INSERT INTO advisers (ID, user_id, department_id)
                              VALUES (@adviserId, @id, @department)", connection, transaction))
                        {
                            command.Parameters.Add("@adviserId", SqlDbType.VarChar, 20).Value = adviser.AdviserId;
                            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = adviser.Id;
                            command.Parameters.Add("@department", SqlDbType.UniqueIdentifier).Value = adviser.DepartmentId;
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            });
        }

        /// <summary>
        /// Saves changes to a user and their student or adviser row in one transaction.
        /// </summary>
        public void Update(User item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            Execute("update the user", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand command = new SqlCommand(
                        @"UPDATE users
                          SET first_name = @first, last_name = @last, email = @email, phone = @phone,
                              DOB = @dob, password = @password, user_type_id = @type
                          WHERE ID = @id", connection, transaction))
                    {
                        AddUserParameters(command, item);
                        command.ExecuteNonQuery();
                    }

                    // Update the role-specific row in the same transaction as the shared user data.
                    Student student = item as Student;
                    if (student != null)
                    {
                        using (SqlCommand command = new SqlCommand(
                            @"UPDATE students SET specializations_id = @specialization, adviser_id = @adviser
                              WHERE user_id = @id", connection, transaction))
                        {
                            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = student.Id;
                            command.Parameters.Add("@specialization", SqlDbType.UniqueIdentifier).Value = student.SpecializationId;
                            command.Parameters.Add("@adviser", SqlDbType.VarChar, 20).Value = (object)student.AdviserId ?? DBNull.Value;
                            command.ExecuteNonQuery();
                        }
                    }

                    Adviser adviser = item as Adviser;
                    if (adviser != null)
                    {
                        using (SqlCommand command = new SqlCommand(
                            "UPDATE advisers SET department_id = @department WHERE user_id = @id", connection, transaction))
                        {
                            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = adviser.Id;
                            command.Parameters.Add("@department", SqlDbType.UniqueIdentifier).Value = adviser.DepartmentId;
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            });
        }

        /// <summary>
        /// Deletes a user with their sessions, address and role data.
        /// </summary>
        public void Delete(Guid id)
        {
            Execute("delete the user", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                using (SqlCommand command = new SqlCommand(
                    // Remove everything that refers to the user, child rows first, so no foreign key blocks the delete.
                    // Advisees of a deleted adviser are kept but become unassigned.
                    @"DELETE i FROM course_plan_items i
                        JOIN course_plan p ON p.ID = i.plan_id
                        JOIN students s ON s.ID = p.student_id
                        WHERE s.user_id = @id;
                      DELETE p FROM course_plan p JOIN students s ON s.ID = p.student_id WHERE s.user_id = @id;
                      DELETE e FROM enrollments e JOIN students s ON s.ID = e.student_id WHERE s.user_id = @id;
                      UPDATE s SET adviser_id = NULL FROM students s JOIN advisers a ON a.ID = s.adviser_id WHERE a.user_id = @id;
                      DELETE FROM sessions WHERE user_id = @id;
                      DELETE FROM addresses WHERE user_id = @id;
                      DELETE FROM students WHERE user_id = @id;
                      DELETE FROM advisers WHERE user_id = @id;
                      DELETE FROM users WHERE ID = @id;", connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    command.ExecuteNonQuery();
                    transaction.Commit();
                }
            });
        }

        /// <summary>
        /// Reads one user from a command's results.
        /// </summary>
        private static User ReadOne(SqlCommand command)
        {
            using (SqlDataReader reader = command.ExecuteReader())
            {
                return reader.Read() ? Map(reader) : null;
            }
        }

        /// <summary>
        /// Creates a user from a data reader using UserFactory.
        /// </summary>
        private static User Map(SqlDataReader reader)
        {
            int userTypeId = reader.GetInt32(reader.GetOrdinal("user_type_id"));
            return UserFactory.CreateUser(userTypeId, reader);
        }

        /// <summary>
        /// Adds the user's shared values as SQL parameters.
        /// </summary>
        private static void AddUserParameters(SqlCommand command, User user)
        {
            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = user.Id;
            command.Parameters.Add("@first", SqlDbType.VarChar, 15).Value = user.FirstName;
            command.Parameters.Add("@last", SqlDbType.VarChar, 15).Value = user.LastName;
            command.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = user.Email;
            command.Parameters.Add("@phone", SqlDbType.VarChar, 20).Value = user.Phone;
            command.Parameters.Add("@dob", SqlDbType.Date).Value = user.DateOfBirth;
            command.Parameters.Add("@password", SqlDbType.VarChar, 255).Value = user.PasswordHash;
            command.Parameters.Add("@type", SqlDbType.Int).Value = (int)user.Type;
        }
    }
}
