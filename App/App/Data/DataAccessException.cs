using System;

namespace App.Data
{
    /// <summary>
    /// The kinds of database problems the app explains to the user.
    /// </summary>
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

    /// <summary>
    /// A database error translated into a message the user can understand.
    /// </summary>
    public class DataAccessException : Exception
    {
        /// <summary>
        /// Creates the exception with its kind, message and the original error.
        /// </summary>
        public DataAccessException(DataErrorKind kind, string message, Exception innerException)
            : base(message, innerException)
        {
            Kind = kind;
        }

        public DataErrorKind Kind { get; }
    }
}
