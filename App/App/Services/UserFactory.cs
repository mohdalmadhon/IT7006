using System;
using System.Data.SqlClient;
using App.Models;

namespace App.Services
{
    public static class UserFactory
    {
        public static User CreateUser(int userTypeId, SqlDataReader reader)
        {
            User user;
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

            user.Id = ReadGuid(reader, "ID");
            user.FirstName = ReadString(reader, "first_name");
            user.LastName = ReadString(reader, "last_name");
            user.Email = ReadString(reader, "email");
            user.Phone = ReadString(reader, "phone");
            user.DateOfBirth = reader.GetDateTime(reader.GetOrdinal("DOB"));
            user.PasswordHash = ReadString(reader, "password");
            return user;
        }

        private static string ReadString(SqlDataReader reader, string column)
        {
            int index = reader.GetOrdinal(column);
            return reader.IsDBNull(index) ? null : reader.GetString(index);
        }

        private static Guid ReadGuid(SqlDataReader reader, string column)
        {
            int index = reader.GetOrdinal(column);
            return reader.IsDBNull(index) ? Guid.Empty : reader.GetGuid(index);
        }
    }
}
