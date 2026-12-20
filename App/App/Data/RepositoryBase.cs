using System;
using System.Configuration;
using System.Data.SqlClient;

namespace App.Data
{
    /// <summary>
    /// Base class for repositories: opens connections and turns SQL errors into friendly messages.
    /// </summary>
    public abstract class RepositoryBase
    {
        /// <summary>
        /// Opens a connection, runs the query and translates any SQL error. action describes the work for error messages.
        /// </summary>
        protected T Query<T>(string action, Func<SqlConnection, T> work)
        {
            try
            {
                // Every query gets its connection from the Singleton and closes it when done.
                using (SqlConnection connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    return work(connection);
                }
            }
            // SQL errors become DataAccessException with a message the user can understand.
            catch (SqlException ex)
            {
                throw SqlErrorTranslator.Translate(ex, action);
            }
            catch (ConfigurationErrorsException ex)
            {
                throw new DataAccessException(DataErrorKind.Configuration,
                    SqlErrorTranslator.MessageFor(DataErrorKind.Configuration, action), ex);
            }
        }

        /// <summary>
        /// Opens a connection, runs the command and translates any SQL error.
        /// </summary>
        protected void Execute(string action, Action<SqlConnection> work)
        {
            Query(action, connection =>
            {
                work(connection);
                return true;
            });
        }
    }
}
