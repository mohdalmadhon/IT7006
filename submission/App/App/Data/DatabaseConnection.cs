using System;
using System.Configuration;
using System.Data.SqlClient;

namespace App.Data
{
    // Gives the whole application one shared access point to the SCAIS LocalDB database, using ADO.NET (System.Data.SqlClient)
    public sealed class DatabaseConnection
    {
        // the one shared instance, created the first time GetInstance() is called
        private static DatabaseConnection instance;

        // lock object so two threads can't create two instances at the same time
        private static readonly object padlock = new object();

        // read once from App.config (<connectionStrings name="SCAIS">)
        private readonly string connectionString;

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

        public SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        // Checks that the database can be reached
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
