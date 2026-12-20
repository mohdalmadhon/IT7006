using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.Models;

namespace App.Data.Repositories
{
    /// <summary>
    /// Reads and saves specializations.
    /// </summary>
    public class SpecializationRepository : RepositoryBase, IRepository<Specialization>
    {
        /// <summary>
        /// Returns the specialization with the given ID.
        /// </summary>
        public Specialization GetById(Guid id)
        {
            return Query("load the specialization", connection =>
            {
                using (SqlCommand command = new SqlCommand("SELECT ID, name FROM specializations WHERE ID = @id", connection))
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
        /// Returns every specialization.
        /// </summary>
        public List<Specialization> GetAll()
        {
            return Query("load the specializations", connection =>
            {
                List<Specialization> specializations = new List<Specialization>();
                using (SqlCommand command = new SqlCommand("SELECT ID, name FROM specializations ORDER BY name", connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        specializations.Add(Map(reader));
                    }
                }
                return specializations;
            });
        }

        /// <summary>
        /// Saves a new specialization.
        /// </summary>
        public void Add(Specialization item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
            if (item.Id == Guid.Empty)
            {
                item.Id = Guid.NewGuid();
            }

            Execute("add the specialization", connection =>
            {
                using (SqlCommand command = new SqlCommand("INSERT INTO specializations (ID, name) VALUES (@id, @name)", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = item.Id;
                    command.Parameters.Add("@name", SqlDbType.VarChar, 45).Value = item.Name;
                    command.ExecuteNonQuery();
                }
            });
        }

        /// <summary>
        /// Saves changes to a specialization.
        /// </summary>
        public void Update(Specialization item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            Execute("rename the specialization", connection =>
            {
                using (SqlCommand command = new SqlCommand("UPDATE specializations SET name = @name WHERE ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = item.Id;
                    command.Parameters.Add("@name", SqlDbType.VarChar, 45).Value = item.Name;
                    command.ExecuteNonQuery();
                }
            });
        }

        /// <summary>
        /// Deletes a specialization.
        /// </summary>
        public void Delete(Guid id)
        {
            Execute("delete the specialization", connection =>
            {
                using (SqlCommand command = new SqlCommand("DELETE FROM specializations WHERE ID = @id", connection))
                {
                    command.Parameters.Add("@id", SqlDbType.UniqueIdentifier).Value = id;
                    command.ExecuteNonQuery();
                }
            });
        }

        /// <summary>
        /// Creates a specialization from a data reader.
        /// </summary>
        private static Specialization Map(SqlDataReader reader)
        {
            return new Specialization
            {
                Id = reader.ReadGuid("ID"),
                Name = reader.ReadString("name")
            };
        }
    }
}
