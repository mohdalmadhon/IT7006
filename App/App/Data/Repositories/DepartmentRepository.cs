using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.Models;

namespace App.Data.Repositories
{
    /// <summary>
    /// Reads and saves departments.
    /// </summary>
    public class DepartmentRepository : RepositoryBase, IRepository<Department>
    {
        /// <summary>
        /// Returns the department with the given ID.
        /// </summary>
        public Department GetById(Guid id)
        {
            return Query("load the department", connection =>
            {
                using (SqlCommand command = new SqlCommand("SELECT ID, name FROM departments WHERE ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.Read() ? Map(reader) : null;
                    }
                }
            });
        }

        /// <summary>
        /// Returns every department.
        /// </summary>
        public List<Department> GetAll()
        {
            return Query("load the departments", connection =>
            {
                List<Department> departments = new List<Department>();
                using (SqlCommand command = new SqlCommand("SELECT ID, name FROM departments ORDER BY name", connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        departments.Add(Map(reader));
                    }
                }
                return departments;
            });
        }

        /// <summary>
        /// Saves a new department.
        /// </summary>
        public void Add(Department item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
            if (item.Id == Guid.Empty)
            {
                item.Id = Guid.NewGuid();
            }

            Execute("add the department", connection =>
            {
                using (SqlCommand command = new SqlCommand("INSERT INTO departments (ID, name) VALUES (@id, @name)", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = item.Id;
                    command.Parameters.Add("@name", SqlDbType.VarChar, 60).Value = item.Name;
                    command.ExecuteNonQuery();
                }
            });
        }

        /// <summary>
        /// Saves changes to a department.
        /// </summary>
        public void Update(Department item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            Execute("rename the department", connection =>
            {
                using (SqlCommand command = new SqlCommand("UPDATE departments SET name = @name WHERE ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = item.Id;
                    command.Parameters.Add("@name", SqlDbType.VarChar, 60).Value = item.Name;
                    command.ExecuteNonQuery();
                }
            });
        }

        /// <summary>
        /// Deletes a department.
        /// </summary>
        public void Delete(Guid id)
        {
            Execute("delete the department", connection =>
            {
                using (SqlCommand command = new SqlCommand("DELETE FROM departments WHERE ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    command.ExecuteNonQuery();
                }
            });
        }

        /// <summary>
        /// Creates a department from a data reader.
        /// </summary>
        private static Department Map(SqlDataReader reader)
        {
            return new Department
            {
                Id = reader.ReadGuid("ID"),
                Name = reader.ReadString("name")
            };
        }
    }
}
