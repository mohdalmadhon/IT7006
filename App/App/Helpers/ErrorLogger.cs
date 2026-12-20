using System;
using System.IO;
using System.Text;

namespace App.Helpers
{
    /// <summary>
    /// Writes errors to a log file for troubleshooting.
    /// </summary>
    public static class ErrorLogger
    {
        private static readonly object padlock = new object();

        public static string LogFolder { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SCAIS", "logs");

        public static string LogFilePath
        {
            get { return Path.Combine(LogFolder, "errors-" + DateTime.Now.ToString("yyyy-MM-dd") + ".log"); }
        }

        /// <summary>
        /// Appends an exception and its context to the log file.
        /// </summary>
        public static void Log(Exception exception, string context = null)
        {
            if (exception == null)
            {
                return;
            }

            StringBuilder entry = new StringBuilder();
            entry.AppendLine(new string('-', 72));
            entry.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            if (!string.IsNullOrEmpty(context))
            {
                entry.Append("  ").Append(context);
            }
            entry.AppendLine();
            entry.AppendLine(exception.ToString());

            try
            {
                lock (padlock)
                {
                    Directory.CreateDirectory(LogFolder);
                    File.AppendAllText(LogFilePath, entry.ToString());
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
