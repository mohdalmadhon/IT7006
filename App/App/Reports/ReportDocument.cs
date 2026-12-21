using System.Collections.Generic;

namespace App.Reports
{
    // A table inside a report: a title, column headers and rows of text
    public class ReportTable
    {
        public ReportTable(string title, params string[] headers)
        {
            Title = title ?? string.Empty;
            Headers = new List<string>(headers ?? new string[0]);
        }

        public string Title { get; }

        public List<string> Headers { get; }

        public List<string[]> Rows { get; } = new List<string[]>();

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

    // A printable report made of a title, summary facts and tables
    public class ReportDocument
    {
        public ReportDocument(string title, string subtitle)
        {
            Title = title ?? string.Empty;
            Subtitle = subtitle ?? string.Empty;
        }

        public string Title { get; }

        public string Subtitle { get; }

        public List<KeyValuePair<string, string>> Facts { get; } = new List<KeyValuePair<string, string>>();

        public List<ReportTable> Tables { get; } = new List<ReportTable>();

        public void AddFact(string label, string value)
        {
            Facts.Add(new KeyValuePair<string, string>(label ?? string.Empty, value ?? string.Empty));
        }

        public ReportTable AddTable(string title, params string[] headers)
        {
            ReportTable table = new ReportTable(title, headers);
            Tables.Add(table);
            return table;
        }
    }
}
