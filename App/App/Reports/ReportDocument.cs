using System.Collections.Generic;

namespace App.Reports
{
    /// <summary>
    /// A table inside a report: a title, column headers and rows of text.
    /// </summary>
    public class ReportTable
    {
        /// <summary>
        /// Creates an empty report table with the given column headers.
        /// </summary>
        public ReportTable(string title, params string[] headers)
        {
            Title = title ?? string.Empty;
            Headers = new List<string>(headers ?? new string[0]);
        }

        public string Title { get; }

        public List<string> Headers { get; }

        public List<string[]> Rows { get; } = new List<string[]>();

        /// <summary>
        /// Adds one row; each value is converted to text.
        /// </summary>
        public void AddRow(params object[] values)
        {
            string[] row = new string[Headers.Count];
            for (int i = 0; i < row.Length; i++)
            {
                row[i] = values != null && i < values.Length && values[i] != null ? values[i].ToString() : string.Empty;
            }
            Rows.Add(row);
        }
    }

    /// <summary>
    /// A printable report made of a title, summary facts and tables. It knows nothing about how it is drawn.
    /// </summary>
    public class ReportDocument
    {
        /// <summary>
        /// Creates an empty report with a title and subtitle.
        /// </summary>
        public ReportDocument(string title, string subtitle)
        {
            Title = title ?? string.Empty;
            Subtitle = subtitle ?? string.Empty;
        }

        public string Title { get; }

        public string Subtitle { get; }

        public List<KeyValuePair<string, string>> Facts { get; } = new List<KeyValuePair<string, string>>();

        public List<ReportTable> Tables { get; } = new List<ReportTable>();

        /// <summary>
        /// Adds a summary fact shown under the title, such as "Approved: 4".
        /// </summary>
        public void AddFact(string label, string value)
        {
            Facts.Add(new KeyValuePair<string, string>(label ?? string.Empty, value ?? string.Empty));
        }

        /// <summary>
        /// Adds a new table to the report and returns it so rows can be added.
        /// </summary>
        public ReportTable AddTable(string title, params string[] headers)
        {
            ReportTable table = new ReportTable(title, headers);
            Tables.Add(table);
            return table;
        }
    }
}
