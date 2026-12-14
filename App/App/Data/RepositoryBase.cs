using System;
using System.Configuration;
using System.Data.SqlClient;

namespace App.Data
{
    public abstract class RepositoryBase
    {
        protected T Query<T>(string action, Func<SqlConnection, T> work)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetInstance().GetConnection())
                {
                    return work(connection);
                }
            }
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
