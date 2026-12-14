using System.Data.SqlClient;

namespace App.Data
{
    public static class SqlErrorTranslator
    {
        public static DataErrorKind Classify(int sqlErrorNumber)
        {
            switch (sqlErrorNumber)
            {
                case 2601:
                case 2627:
                    return DataErrorKind.Duplicate;
                case 547:
                    return DataErrorKind.InUse;
                case 515:
                case 245:
                case 8114:
                case 8152:
                case 2628:
                    return DataErrorKind.InvalidData;
                case -2:
                    return DataErrorKind.Timeout;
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

        public static DataAccessException Translate(SqlException exception, string action)
        {
            DataErrorKind kind = Classify(exception.Number);
            return new DataAccessException(kind, MessageFor(kind, action), exception);
        }
    }
}
