using System;
using System.Configuration;
using System.Data.SqlClient;

namespace App.Data
{
    /// <summary>
    /// Gives the whole application one shared access point to the SCAIS
    /// LocalDB database, using ADO.NET (System.Data.SqlClient).
    ///
    /// Design pattern: Singleton. The constructor is private, so the only way
    /// to get an instance is GetInstance(), which always returns the same object.
    /// </summary>
    public sealed class DatabaseConnection
    {
        // the one shared instance, created the first time GetInstance() is called
        private static DatabaseConnection instance;

        // lock object so two threads can't create two instances at the same time
        private static readonly object padlock = new object();

        // read once from App.config (<connectionStrings name="SCAIS">)
        private readonly string connectionString;

        /// <summary>
        /// Private constructor: reads the connection string from App.config.
        /// Nobody outside this class can call "new DatabaseConnection()".
        /// </summary>
        private DatabaseConnection()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["SCAIS"];
            if (settings == null)
            {
                throw new ConfigurationErrorsException(
                    "Connection string 'SCAIS' is missing from App.config.");
            }
            connectionString = settings.ConnectionString;
        }

        /// <summary>
        /// Returns the single shared DatabaseConnection, creating it on first use.
        /// </summary>
        public static DatabaseConnection GetInstance()
        {
            lock (padlock)
            {
                if (instance == null)
                {
                    instance = new DatabaseConnection();
                }
                return instance;
            }
        }

        /// <summary>
        /// Opens and returns a new SqlConnection to the SCAIS database.
        /// The caller must close it, so always use it in a using block:
        /// <code>
        /// using (SqlConnection conn = DatabaseConnection.GetInstance().GetConnection())
        /// using (SqlCommand cmd = new SqlCommand("SELECT ...", conn))
        /// {
        ///     ...
        /// }
        /// </code>
        /// ADO.NET pools connections behind the scenes, so opening a new one
        /// for every query is cheap and is the recommended way.
        /// </summary>
        public SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// Checks that the database can be reached. Returns true when a
        /// connection opens and a simple query runs; otherwise false, with
        /// the reason in errorMessage. Useful for a startup check.
        /// </summary>
        public bool TestConnection(out string errorMessage)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                using (SqlCommand command = new SqlCommand("SELECT 1", connection))
                {
                    command.ExecuteScalar();
                }
                errorMessage = null;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
