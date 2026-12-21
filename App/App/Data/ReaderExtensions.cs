using System;
using System.Data.SqlClient;

namespace App.Data
{
    // Helpers for reading typed values from a data reader
    public static class ReaderExtensions
    {
        public static Guid ReadGuid(this SqlDataReader reader, string column)
        {
            return reader.GetGuid(reader.GetOrdinal(column));
        }

        public static Guid? ReadNullableGuid(this SqlDataReader reader, string column)
        {
            int index = reader.GetOrdinal(column);
            return reader.IsDBNull(index) ? (Guid?)null : reader.GetGuid(index);
        }

        public static string ReadString(this SqlDataReader reader, string column)
        {
            int index = reader.GetOrdinal(column);
            return reader.IsDBNull(index) ? null : reader.GetString(index);
        }

        public static int ReadInt(this SqlDataReader reader, string column)
        {
            return reader.GetInt32(reader.GetOrdinal(column));
        }

        public static DateTime ReadDate(this SqlDataReader reader, string column)
        {
            return reader.GetDateTime(reader.GetOrdinal(column));
        }

        public static object OrDbNull(this object value)
        {
            return value ?? DBNull.Value;
        }
    }
}
