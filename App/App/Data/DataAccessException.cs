using System;

namespace App.Data
{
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
