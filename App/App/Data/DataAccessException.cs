using System;

namespace App.Data
{
    // The kinds of database problems the app explains to the user
    public enum DataErrorKind
    {
        ConnectionFailed,
        Configuration,
        Duplicate,
        InUse,
        InvalidData,
        Timeout,
        Unknown
    }

    // A database error translated into a message the user can understand
    public class DataAccessException : Exception
    {
        public DataAccessException(DataErrorKind kind, string message, Exception innerException)
            : base(message, innerException)
        {
            Kind = kind;
        }

        public DataErrorKind Kind { get; }
    }
}
