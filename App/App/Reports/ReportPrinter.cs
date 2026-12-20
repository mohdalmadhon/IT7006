using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace App.Reports
{
    /// <summary>
    /// Prints a report or saves it as a PDF using "Microsoft Print to PDF".
    /// </summary>
    public class ReportPrinter : IDisposable
    {
        public const string PdfPrinterName = "Microsoft Print to PDF";

        private readonly ReportDocument report;
        private readonly PrintDocument document = new PrintDocument();
        private readonly Font titleFont = new Font("Segoe UI", 18f, FontStyle.Bold);
        private readonly Font subtitleFont = new Font("Segoe UI", 9f);
        private readonly Font headingFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        private readonly Font labelFont = new Font("Consolas", 8f, FontStyle.Bold);
        private readonly Font cellFont = new Font("Segoe UI", 9f);
        private int tableIndex;
        private int rowIndex;
        private int pageNumber;
        private bool headerDone;

        /// <summary>
        /// Prepares a printer for the given report.
        /// </summary>
        public ReportPrinter(ReportDocument report)
        {
            this.report = report ?? throw new ArgumentNullException(nameof(report));
            document.DocumentName = report.Title;
            document.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60);
            document.BeginPrint += (sender, e) =>
            {
                tableIndex = 0;
                rowIndex = 0;
                pageNumber = 0;
                headerDone = false;
            };
            document.PrintPage += PrintPage;
        }

        public static bool PdfPrinterInstalled
        {
            get { return PrinterSettings.InstalledPrinters.Cast<string>().Any(p => p == PdfPrinterName); }
        }

        /// <summary>
        /// Shows the Windows print dialog and prints if the user confirms. Returns true if the report was printed.
        /// </summary>
        public bool ShowPrintDialog(IWin32Window owner)
        {
            using (PrintDialog dialog = new PrintDialog { Document = document, UseEXDialog = true })
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK)
                {
                    return false;
                }
                document.Print();
                return true;
            }
        }

        /// <summary>
        /// Saves the report as a PDF file at the given path.
        /// </summary>
        public void ExportPdf(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Choose where to save the PDF.", nameof(path));
            }
            if (!PdfPrinterInstalled)
            {
                throw new InvalidOperationException("\"" + PdfPrinterName + "\" isn't installed on this computer.");
            }
            if (File.Exists(path))
            {
                File.Delete(path);
            }
            document.PrinterSettings = new PrinterSettings
            {
                PrinterName = PdfPrinterName,
                PrintToFile = true,
                PrintFileName = path
            };
            document.PrintController = new StandardPrintController();
            document.Print();
        }

        /// <summary>
        /// Releases the print document and fonts.
        /// </summary>
        public void Dispose()
        {
            document.Dispose();
            titleFont.Dispose();
            subtitleFont.Dispose();
            headingFont.Dispose();
            labelFont.Dispose();
            cellFont.Dispose();
        }

        /// <summary>
        /// Draws one page of the report and tells Windows whether more pages follow.
        /// </summary>
        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle area = e.MarginBounds;
            float y = area.Top;
            pageNumber++;

            // The title, subtitle and summary facts are printed once, at the top of the first page.
            if (!headerDone)
            {
                g.DrawString(report.Title, titleFont, Brushes.Black, area.Left, y);
                y += titleFont.GetHeight(g) + 2;
                g.DrawString(report.Subtitle.ToUpperInvariant(), subtitleFont, Brushes.DimGray, area.Left, y);
                y += subtitleFont.GetHeight(g) + 4;
                g.DrawString("Printed " + DateTime.Now.ToString("d MMM yyyy, HH:mm"), subtitleFont, Brushes.DimGray, area.Left, y);
                y += subtitleFont.GetHeight(g) + 10;
                using (Pen rule = new Pen(Color.Black, 2))
                {
                    g.DrawLine(rule, area.Left, y, area.Right, y);
                }
                y += 14;

                if (report.Facts.Count > 0)
                {
                    // Facts are laid out four to a row.
                    float columnWidth = area.Width / (float)Math.Min(4, report.Facts.Count);
                    for (int i = 0; i < report.Facts.Count; i++)
                    {
                        int column = i % 4;
                        if (i > 0 && column == 0)
                        {
                            y += 46;
                        }
                        float x = area.Left + column * columnWidth;
                        g.DrawString(report.Facts[i].Key.ToUpperInvariant(), labelFont, Brushes.DimGray, x, y);
                        g.DrawString(report.Facts[i].Value, headingFont, Brushes.Black, x, y + 14);
                    }
                    y += 56;
                }
                headerDone = true;
            }

            // tableIndex and rowIndex remember where the last page stopped, so the next page continues from there.
            while (tableIndex < report.Tables.Count)
            {
                ReportTable table = report.Tables[tableIndex];
                float rowHeight = cellFont.GetHeight(g) + 10;
                if (rowIndex == 0)
                {
                    // Don't start a table at the bottom of a page with room for only its title; move it to the next page.
                    if (y + headingFont.GetHeight(g) + rowHeight * 3 > area.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                    g.DrawString(table.Title, headingFont, Brushes.Black, area.Left, y);
                    y += headingFont.GetHeight(g) + 6;
                }

                float[] widths = ColumnWidths(g, table, area.Width);
                y = DrawRow(g, table.Headers.Select(h => h.ToUpperInvariant()).ToArray(), widths, area.Left, y, rowHeight, labelFont, true);

                if (table.Rows.Count == 0)
                {
                    g.DrawString("No rows", cellFont, Brushes.DimGray, area.Left + 4, y + 4);
                    y += rowHeight;
                }

                while (rowIndex < table.Rows.Count)
                {
                    // The page is full: ask Windows for another page and continue from this row.
                    if (y + rowHeight > area.Bottom - 20)
                    {
                        e.HasMorePages = true;
                        DrawFooter(g, area);
                        return;
                    }
                    y = DrawRow(g, table.Rows[rowIndex], widths, area.Left, y, rowHeight, cellFont, false);
                    rowIndex++;
                }

                tableIndex++;
                rowIndex = 0;
                y += 22;
            }

            DrawFooter(g, area);
            e.HasMorePages = false;
        }

        /// <summary>
        /// Draws one table row and returns its bottom position.
        /// </summary>
        private float DrawRow(Graphics g, IList<string> values, float[] widths, float left, float y, float height, Font font, bool header)
        {
            if (header)
            {
                using (SolidBrush shade = new SolidBrush(Color.FromArgb(244, 244, 242)))
                {
                    g.FillRectangle(shade, left, y, widths.Sum(), height);
                }
            }
            float x = left;
            using (StringFormat format = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center })
            {
                for (int i = 0; i < widths.Length; i++)
                {
                    string text = i < values.Count ? values[i] : string.Empty;
                    g.DrawString(text, font, header ? Brushes.DimGray : Brushes.Black,
                        new RectangleF(x + 4, y, widths[i] - 8, height), format);
                    x += widths[i];
                }
            }
            using (Pen line = new Pen(header ? Color.Black : Color.Gainsboro, header ? 1.5f : 1f))
            {
                g.DrawLine(line, left, y + height, left + widths.Sum(), y + height);
            }
            return y + height;
        }

        /// <summary>
        /// Works out column widths from the longest text in each column, scaled to fit the page.
        /// </summary>
        private float[] ColumnWidths(Graphics g, ReportTable table, float total)
        {
            float[] widths = new float[table.Headers.Count];
            for (int i = 0; i < widths.Length; i++)
            {
                float widest = g.MeasureString(table.Headers[i], labelFont).Width;
                foreach (string[] row in table.Rows)
                {
                    widest = Math.Max(widest, g.MeasureString(row[i], cellFont).Width);
                }
                widths[i] = widest + 16;
            }
            float sum = widths.Sum();
            if (sum <= 0)
            {
                return widths;
            }
            float scale = total / sum;
            return widths.Select(w => w * scale).ToArray();
        }

        /// <summary>
        /// Draws the page number and print date at the bottom of the page.
        /// </summary>
        private void DrawFooter(Graphics g, Rectangle area)
        {
            string text = "SCAIS · " + report.Title + " · page " + pageNumber;
            g.DrawString(text, labelFont, Brushes.DimGray, area.Left, area.Bottom + 10);
        }
    }
}
