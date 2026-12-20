using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace App.Data
{
    /// <summary>
    /// Creates the SCAIS database from the SQL scripts when it is missing, empty or built from older scripts.
    /// </summary>
    public static class DatabaseInitializer
    {
        private const string ServerConnection =
            @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30";

        private static readonly string[] Scripts = { "SCAIS_Schema.sql", "SCAIS_Seed.sql" };

        /// <summary>
        /// Builds the database if needed. Returns true if a new database was created.
        /// </summary>
        public static bool EnsureDatabase()
        {
            string databasePath = GetDatabasePath();
            string folder = Path.GetDirectoryName(databasePath);
            string fingerprint = TryScriptFingerprint(folder);
            // Keep the existing database unless it is missing, empty, or was built from older SQL scripts.
            bool hasDatabase = File.Exists(databasePath) && new FileInfo(databasePath).Length > 0;
            if (hasDatabase && (fingerprint == null
                || string.Equals(ReadFingerprint(FingerprintPath(databasePath)), fingerprint, StringComparison.Ordinal)))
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

            if (fingerprint != null)
            {
                // Remember which scripts built this database so it is only rebuilt when they change.
                WriteFingerprint(FingerprintPath(databasePath), fingerprint);
                CopyToProjectFolder(databasePath, fingerprint);
            }
            return true;
        }

        /// <summary>
        /// Returns a SHA-256 fingerprint of the SQL scripts, ignoring line-ending differences.
        /// </summary>
        public static string ScriptFingerprint(string folder)
        {
            StringBuilder text = new StringBuilder();
            foreach (string script in LoadScripts(folder))
            {
                text.Append(script.Replace("\r", string.Empty)).Append('\n');
            }

            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(text.ToString()));
                return BitConverter.ToString(hash).Replace("-", string.Empty);
            }
        }

        /// <summary>
        /// Returns the script fingerprint, or null if the scripts cannot be read.
        /// </summary>
        private static string TryScriptFingerprint(string folder)
        {
            try
            {
                return ScriptFingerprint(folder);
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>
        /// Returns the path of the file that stores which scripts built the database.
        /// </summary>
        private static string FingerprintPath(string databasePath)
        {
            return Path.Combine(Path.GetDirectoryName(databasePath),
                Path.GetFileNameWithoutExtension(databasePath) + ".seed");
        }

        /// <summary>
        /// Reads the stored fingerprint, or returns null if it is missing.
        /// </summary>
        private static string ReadFingerprint(string path)
        {
            try
            {
                return File.Exists(path) ? File.ReadAllText(path).Trim() : null;
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>
        /// Saves the fingerprint next to the database file.
        /// </summary>
        private static void WriteFingerprint(string path, string fingerprint)
        {
            try
            {
                File.WriteAllText(path, fingerprint);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>
        /// Returns the full path of the database file from the connection string.
        /// </summary>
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

        /// <summary>
        /// Creates a new database file in LocalDB, runs the schema and seed scripts, then detaches it.
        /// </summary>
        private static void Create(string databasePath)
        {
            string folder = Path.GetDirectoryName(databasePath);
            string logPath = Path.Combine(folder, Path.GetFileNameWithoutExtension(databasePath) + "_log.ldf");
            // A unique temporary name avoids clashing with any database LocalDB still remembers.
            string databaseName = "SCAIS_" + Guid.NewGuid().ToString("N");
            List<string> scripts = LoadScripts(folder);
            Directory.CreateDirectory(folder);

            using (SqlConnection master = new SqlConnection(ServerConnection))
            {
                master.Open();
                // Free the file if LocalDB still has an old database attached to it.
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
                // Run the schema script, then the seed script, one GO batch at a time.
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

            // Close pooled connections and detach the database so the app can attach the file itself.
            SqlConnection.ClearAllPools();
            using (SqlConnection master = new SqlConnection(ServerConnection))
            {
                master.Open();
                Run(master, "ALTER DATABASE " + Quote(databaseName) + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE");
                Run(master, "EXEC sp_detach_db N'" + Escape(databaseName) + "'");
            }
        }

        /// <summary>
        /// Reads the schema and seed scripts from the database folder.
        /// </summary>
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

        /// <summary>
        /// Detaches or drops any LocalDB database still registered to the same file.
        /// </summary>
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

        /// <summary>
        /// Copies a newly built database back into the project's Database folder so it can be committed.
        /// </summary>
        private static void CopyToProjectFolder(string databasePath, string fingerprint)
        {
            try
            {
                string projectCopy = Path.GetFullPath(Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Database", Path.GetFileName(databasePath)));
                if (string.Equals(projectCopy, databasePath, StringComparison.OrdinalIgnoreCase) || !File.Exists(projectCopy))
                {
                    return;
                }

                string projectFingerprint = FingerprintPath(projectCopy);
                bool outdated = new FileInfo(projectCopy).Length == 0
                    || !string.Equals(ReadFingerprint(projectFingerprint), fingerprint, StringComparison.Ordinal);
                if (outdated)
                {
                    File.Copy(databasePath, projectCopy, true);
                    File.WriteAllText(projectFingerprint, fingerprint);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>
        /// Runs one SQL statement.
        /// </summary>
        private static void Run(SqlConnection connection, string sql)
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.CommandTimeout = 120;
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Deletes a file if it exists.
        /// </summary>
        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        /// <summary>
        /// Wraps a database name in square brackets.
        /// </summary>
        private static string Quote(string name)
        {
            return "[" + name.Replace("]", "]]") + "]";
        }

        /// <summary>
        /// Escapes single quotes for use inside a SQL string.
        /// </summary>
        private static string Escape(string value)
        {
            return value.Replace("'", "''");
        }
    }
}
