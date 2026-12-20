using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using App.Data;

namespace App.Helpers
{
    /// <summary>
    /// Turns exceptions into friendly messages and shows them.
    /// </summary>
    public static class ErrorHandler
    {
        /// <summary>
        /// Returns a message the user can understand for any exception.
        /// </summary>
        public static string FriendlyMessage(Exception exception)
        {
            DataAccessException dataError = exception as DataAccessException;
            if (dataError != null)
            {
                return dataError.Message;
            }

            SqlException sqlError = exception as SqlException;
            if (sqlError != null)
            {
                return SqlErrorTranslator.MessageFor(SqlErrorTranslator.Classify(sqlError.Number), "finish the request");
            }

            if (exception is ConfigurationErrorsException)
            {
                return SqlErrorTranslator.MessageFor(DataErrorKind.Configuration, "start");
            }

            return "Something unexpected went wrong. The details were saved to the error log.";
        }

        /// <summary>
        /// Logs an exception and shows it to the user. fatal closes the app after the message.
        /// </summary>
        public static void Handle(Exception exception, bool fatal)
        {
            ErrorLogger.Log(exception, fatal ? "Unhandled error, application closing" : "Unhandled error");

            string text = FriendlyMessage(exception)
                + (fatal ? Environment.NewLine + Environment.NewLine + "SCAIS has to close." : string.Empty)
                + Environment.NewLine + Environment.NewLine + "Error log: " + ErrorLogger.LogFilePath;

            MessageBox.Show(text, "SCAIS - Error", MessageBoxButtons.OK,
                fatal ? MessageBoxIcon.Error : MessageBoxIcon.Warning);
        }
    }
}
