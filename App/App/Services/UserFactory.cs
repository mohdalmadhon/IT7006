using System;
using System.Data.SqlClient;
using App.Models;

namespace App.Services
{
    /// <summary>
    /// Factory pattern: creates the right User subclass from a database row.
    /// </summary>
    public static class UserFactory
    {
        /// <summary>
        /// Creates a Student, Adviser or Admin depending on the user type, and fills the shared fields.
        /// </summary>
        public static User CreateUser(int userTypeId, SqlDataReader reader)
        {
            User user;
            // Pick the subclass from the role and read the columns only that role has.
            switch ((UserType)userTypeId)
            {
                case UserType.Student:
                    user = new Student
                    {
                        StudentId = ReadString(reader, "student_id"),
                        SpecializationId = ReadGuid(reader, "specializations_id"),
                        AdviserId = ReadString(reader, "student_adviser_id")
                    };
                    break;
                case UserType.Adviser:
                    user = new Adviser
                    {
                        AdviserId = ReadString(reader, "adviser_id"),
                        DepartmentId = ReadGuid(reader, "department_id")
                    };
                    break;
                case UserType.Admin:
                    user = new Admin();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(userTypeId), "Unknown user type: " + userTypeId);
            }

            // Fields shared by every role are filled the same way for all subclasses.
            user.Id = ReadGuid(reader, "ID");
            user.FirstName = ReadString(reader, "first_name");
            user.LastName = ReadString(reader, "last_name");
            user.Email = ReadString(reader, "email");
            user.Phone = ReadString(reader, "phone");
            user.DateOfBirth = reader.GetDateTime(reader.GetOrdinal("DOB"));
            user.PasswordHash = ReadString(reader, "password");
            return user;
        }

        /// <summary>
        /// Reads a text column, returning null for database NULL.
        /// </summary>
        private static string ReadString(SqlDataReader reader, string column)
        {
            int index = reader.GetOrdinal(column);
            return reader.IsDBNull(index) ? null : reader.GetString(index);
        }

        /// <summary>
        /// Reads a GUID column.
        /// </summary>
        private static Guid ReadGuid(SqlDataReader reader, string column)
        {
            int index = reader.GetOrdinal(column);
            return reader.IsDBNull(index) ? Guid.Empty : reader.GetGuid(index);
        }
    }
}
