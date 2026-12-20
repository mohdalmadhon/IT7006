using System;
using System.Data.SqlClient;

namespace App.Data
{
    /// <summary>
    /// Helpers for reading typed values from a data reader.
    /// </summary>
    public static class ReaderExtensions
    {
        /// <summary>
        /// Reads a GUID column.
        /// </summary>
        public static Guid ReadGuid(this SqlDataReader reader, string column)
        {
            return reader.GetGuid(reader.GetOrdinal(column));
        }

        /// <summary>
        /// Reads a GUID column that may be NULL.
        /// </summary>
        public static Guid? ReadNullableGuid(this SqlDataReader reader, string column)
        {
            int index = reader.GetOrdinal(column);
            return reader.IsDBNull(index) ? (Guid?)null : reader.GetGuid(index);
        }

        /// <summary>
        /// Reads a text column, returning null for NULL.
        /// </summary>
        public static string ReadString(this SqlDataReader reader, string column)
        {
            int index = reader.GetOrdinal(column);
            return reader.IsDBNull(index) ? null : reader.GetString(index);
        }

        /// <summary>
        /// Reads an integer column.
        /// </summary>
        public static int ReadInt(this SqlDataReader reader, string column)
        {
            return reader.GetInt32(reader.GetOrdinal(column));
        }

        /// <summary>
        /// Reads a date column.
        /// </summary>
        public static DateTime ReadDate(this SqlDataReader reader, string column)
        {
            return reader.GetDateTime(reader.GetOrdinal(column));
        }

        /// <summary>
        /// Returns DBNull for null values so they can be used as SQL parameters.
        /// </summary>
        public static object OrDbNull(this object value)
        {
            return value ?? DBNull.Value;
        }
    }
}
