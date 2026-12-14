using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace App.Data
{
    public static class DatabaseInitializer
    {
        private const string ServerConnection =
            @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30";

        private static readonly string[] Scripts = { "SCAIS_Schema.sql", "SCAIS_Seed.sql" };

        public static bool EnsureDatabase()
        {
            string databasePath = GetDatabasePath();
            if (File.Exists(databasePath) && new FileInfo(databasePath).Length > 0)
            {
                return false;
            }

            try
            {
                Create(databasePath);
            }
            catch (SqlException ex)
            {
                throw SqlErrorTranslator.Translate(ex, "create the SCAIS database");
            }
            catch (IOException ex)
            {
                throw new DataAccessException(DataErrorKind.ConnectionFailed,
                    "Couldn't create the SCAIS database: " + ex.Message, ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new DataAccessException(DataErrorKind.ConnectionFailed,
                    "Couldn't create the SCAIS database: " + ex.Message, ex);
            }

            CopyToProjectFolderIfEmpty(databasePath);
            return true;
        }

        public static string GetDatabasePath()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["SCAIS"];
            if (settings == null)
            {
                throw new DataAccessException(DataErrorKind.Configuration,
                    SqlErrorTranslator.MessageFor(DataErrorKind.Configuration, "start"), null);
            }

            string file = new SqlConnectionStringBuilder(settings.ConnectionString).AttachDBFilename;
            string dataDirectory = AppDomain.CurrentDomain.GetData("DataDirectory") as string;
            if (string.IsNullOrEmpty(dataDirectory))
            {
                dataDirectory = AppDomain.CurrentDomain.BaseDirectory;
            }

            string relative = file.Replace("|DataDirectory|", string.Empty).TrimStart('\\', '/');
            return Path.GetFullPath(Path.IsPathRooted(relative) ? relative : Path.Combine(dataDirectory, relative));
        }

        private static void Create(string databasePath)
        {
            string folder = Path.GetDirectoryName(databasePath);
            string logPath = Path.Combine(folder, Path.GetFileNameWithoutExtension(databasePath) + "_log.ldf");
            string databaseName = "SCAIS_" + Guid.NewGuid().ToString("N");
            List<string> scripts = LoadScripts(folder);
            Directory.CreateDirectory(folder);

            using (SqlConnection master = new SqlConnection(ServerConnection))
            {
                master.Open();
                RemoveStaleRegistrations(master, databasePath);
                DeleteIfExists(databasePath);
                DeleteIfExists(logPath);
                Run(master, "CREATE DATABASE " + Quote(databaseName)
                    + " ON PRIMARY (NAME = N'SCAIS', FILENAME = N'" + Escape(databasePath) + "')"
                    + " LOG ON (NAME = N'SCAIS_log', FILENAME = N'" + Escape(logPath) + "')");
            }

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ServerConnection)
            {
                InitialCatalog = databaseName
            };
            using (SqlConnection database = new SqlConnection(builder.ConnectionString))
            {
                database.Open();
                foreach (string script in scripts)
                {
                    foreach (string batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
                    {
                        if (!string.IsNullOrWhiteSpace(batch))
                        {
                            Run(database, batch);
                        }
                    }
                }
            }

            SqlConnection.ClearAllPools();
            using (SqlConnection master = new SqlConnection(ServerConnection))
            {
                master.Open();
                Run(master, "ALTER DATABASE " + Quote(databaseName) + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
                Run(master, "EXEC sp_detach_db N'" + Escape(databaseName) + "'");
            }
        }

        private static List<string> LoadScripts(string folder)
        {
            List<string> scripts = new List<string>();
            foreach (string name in Scripts)
            {
                string path = Path.Combine(folder, name);
                if (!File.Exists(path))
                {
                    throw new FileNotFoundException("The database script " + name + " is missing from " + folder + ".", path);
                }
                scripts.Add(File.ReadAllText(path));
            }
            return scripts;
        }

        private static void RemoveStaleRegistrations(SqlConnection master, string databasePath)
        {
            List<string> names = new List<string>();
            using (SqlCommand command = new SqlCommand(
                @"SELECT DISTINCT d.name
                  FROM sys.databases d
                  LEFT JOIN sys.master_files f ON f.database_id = d.database_id
                  WHERE d.name = @path OR f.physical_name = @path", master))
            {
                command.Parameters.Add("@path", SqlDbType.NVarChar, 260).Value = databasePath;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        names.Add(reader.GetString(0));
                    }
                }
            }

            foreach (string name in names)
            {
                try
                {
                    Run(master, "ALTER DATABASE " + Quote(name) + " SET OFFLINE WITH ROLLBACK IMMEDIATE");
                }
                catch (SqlException)
                {
                }
                try
                {
                    Run(master, "EXEC sp_detach_db N'" + Escape(name) + "'");
                }
                catch (SqlException)
                {
                    try
                    {
                        Run(master, "DROP DATABASE " + Quote(name));
                    }
                    catch (SqlException)
                    {
                    }
                }
            }
        }

        private static void CopyToProjectFolderIfEmpty(string databasePath)
        {
            try
            {
                string projectCopy = Path.GetFullPath(Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Database", Path.GetFileName(databasePath)));
                if (!string.Equals(projectCopy, databasePath, StringComparison.OrdinalIgnoreCase)
                    && File.Exists(projectCopy)
                    && new FileInfo(projectCopy).Length == 0)
                {
                    File.Copy(databasePath, projectCopy, true);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        private static void Run(SqlConnection connection, string sql)
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.CommandTimeout = 120;
                command.ExecuteNonQuery();
            }
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        private static string Quote(string name)
        {
            return "[" + name.Replace("]", "]]") + "]";
        }

        private static string Escape(string value)
        {
            return value.Replace("'", "''");
        }
    }
}
