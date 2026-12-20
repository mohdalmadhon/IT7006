using System.Data.SqlClient;

namespace App.Data
{
    /// <summary>
    /// Turns SQL Server error numbers into kinds of problems and messages for the user.
    /// </summary>
    public static class SqlErrorTranslator
    {
        /// <summary>
        /// Returns the kind of problem for a SQL Server error number.
        /// </summary>
        public static DataErrorKind Classify(int sqlErrorNumber)
        {
            switch (sqlErrorNumber)
            {
                // Unique key or primary key violation: the value already exists.
                case 2601:
                case 2627:
                    return DataErrorKind.Duplicate;
                // Foreign key violation: the row is still used by other records.
                case 547:
                    return DataErrorKind.InUse;
                // NULL in a required column, wrong type, or text too long.
                case 515:
                case 245:
                case 8114:
                case 8152:
                case 2628:
                    return DataErrorKind.InvalidData;
                // The command took too long.
                case -2:
                    return DataErrorKind.Timeout;
                // Network or login errors: LocalDB is not running or cannot be reached.
                case -1:
                case 2:
                case 26:
                case 53:
                case 233:
                case 4060:
                case 5120:
                case 15350:
                case 18456:
                case 10054:
                case 10060:
                    return DataErrorKind.ConnectionFailed;
                default:
                    return DataErrorKind.Unknown;
            }
        }

        /// <summary>
        /// Returns a friendly message for a kind of problem and the action that failed.
        /// </summary>
        public static string MessageFor(DataErrorKind kind, string action)
        {
            switch (kind)
            {
                case DataErrorKind.ConnectionFailed:
                    return "Can't connect to the SCAIS database. Make sure SQL Server LocalDB is installed and SCAIS.mdf is in the Database folder.";
                case DataErrorKind.Configuration:
                    return "The SCAIS connection string is missing from App.config.";
                case DataErrorKind.Duplicate:
                    return "Couldn't " + action + ": a record with the same details already exists.";
                case DataErrorKind.InUse:
                    return "Couldn't " + action + ": it is still linked to other records.";
                case DataErrorKind.InvalidData:
                    return "Couldn't " + action + ": a value is missing, in the wrong format or too long.";
                case DataErrorKind.Timeout:
                    return "Couldn't " + action + ": the database took too long to respond. Please try again.";
                default:
                    return "Couldn't " + action + " because of a database error.";
            }
        }

        /// <summary>
        /// Turns a SqlException into a DataAccessException with a friendly message.
        /// </summary>
        public static DataAccessException Translate(SqlException exception, string action)
        {
            DataErrorKind kind = Classify(exception.Number);
            return new DataAccessException(kind, MessageFor(kind, action), exception);
        }
    }
}
