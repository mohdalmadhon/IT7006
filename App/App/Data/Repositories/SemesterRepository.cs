using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.Models;

namespace App.Data.Repositories
{
    // Reads and saves semesters
    public class SemesterRepository : RepositoryBase, IRepository<Semester>
    {
        private const string SelectSemesters = "SELECT ID, year, semester_number, start_date, end_date FROM semesters";

        public Semester GetById(Guid id)
        {
            return Query("load the semester", connection =>
            {
                using (SqlCommand command = new SqlCommand(SelectSemesters + " WHERE ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    return ReadOne(command);
                }
            });
        }

        public List<Semester> GetAll()
        {
            return Query("load the semesters", connection =>
            {
                List<Semester> semesters = new List<Semester>();
                using (SqlCommand command = new SqlCommand(SelectSemesters + " ORDER BY start_date", connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        semesters.Add(Map(reader));
                    }
                }
                return semesters;
            });
        }

        public Semester GetCurrent()
        {
            return Query("find the current semester", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    SelectSemesters + " WHERE @today BETWEEN start_date AND end_date", connection))
                {
                    command.Parameters.Add("@today", SqlDbType.Date).Value = DateTime.Today;
                    return ReadOne(command);
                }
            });
        }

        public Semester GetNext()
        {
            return Query("find the next semester", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    "SELECT TOP 1 ID, year, semester_number, start_date, end_date FROM semesters WHERE start_date > @today ORDER BY start_date", connection))
                {
                    command.Parameters.Add("@today", SqlDbType.Date).Value = DateTime.Today;
                    return ReadOne(command);
                }
            });
        }

        // Saves a new semester
        public void Add(Semester item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
            if (item.Id == Guid.Empty)
            {
                item.Id = Guid.NewGuid();
            }

            Execute("add the semester", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    @"INSERT INTO semesters (ID, year, semester_number, start_date, end_date)
                      VALUES (@id, @year, @number, @start, @end)", connection))
                {
                    AddParameters(command, item);
                    command.ExecuteNonQuery();
                }
            });
        }

        // Saves changes to a semester
        public void Update(Semester item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            Execute("update the semester", connection =>
            {
                using (SqlCommand command = new SqlCommand(
                    @"UPDATE semesters SET year = @year, semester_number = @number, start_date = @start, end_date = @end
                      WHERE ID = @id", connection))
                {
                    AddParameters(command, item);
                    command.ExecuteNonQuery();
                }
            });
        }

        public void Delete(Guid id)
        {
            Execute("delete the semester", connection =>
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                using (SqlCommand command = new SqlCommand(
                    @"DELETE FROM course_offerings WHERE semester_id = @id;
                      DELETE FROM semesters WHERE ID = @id;", connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    command.ExecuteNonQuery();
                    transaction.Commit();
                }
            });
        }

        internal static Semester Map(SqlDataReader reader, string idColumn = "ID", string yearColumn = "year",
            string numberColumn = "semester_number", string startColumn = "start_date", string endColumn = "end_date")
        {
            return new Semester
            {
                Id = reader.ReadGuid(idColumn),
                Year = reader.ReadInt(yearColumn),
                SemesterNumber = reader.ReadInt(numberColumn),
                StartDate = reader.ReadDate(startColumn),
                EndDate = reader.ReadDate(endColumn)
            };
        }

        private static Semester ReadOne(SqlCommand command)
        {
            using (SqlDataReader reader = command.ExecuteReader())
            {
                return reader.Read() ? Map(reader) : null;
            }
        }

        private static void AddParameters(SqlCommand command, Semester semester)
        {
            command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = semester.Id;
            command.Parameters.Add("@year", SqlDbType.Int).Value = semester.Year;
            command.Parameters.Add("@number", SqlDbType.Int).Value = semester.SemesterNumber;
            command.Parameters.Add("@start", SqlDbType.Date).Value = semester.StartDate;
            command.Parameters.Add("@end", SqlDbType.Date).Value = semester.EndDate;
        }
    }
}
