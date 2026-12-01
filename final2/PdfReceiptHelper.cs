using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace test1
{
    /// <summary>
    /// Generates a PDF Statement of Account / Official Receipt directly without external dependencies.
    /// </summary>
    internal static class PdfReceiptHelper
    {
        private const double PageWidth = 612.0;   // Letter width in points
        private const double PageHeight = 792.0;  // Letter height in points
        private const double Margin = 40.0;

        public static void ExportStatementOfAccountPdf(
            Form owner,
            int contractId,
            string customerName,
            string unitModel,
            decimal totalAmount,
            decimal remainingBalance,
            string cashierName,
            DataGridView scheduleGrid)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Save Statement of Account (PDF)";
                sfd.Filter = "PDF Document (*.pdf)|*.pdf";
                sfd.FileName = $"Receipt_Contract_{contractId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (sfd.ShowDialog(owner) != DialogResult.OK)
                    return;

                try
                {
                    byte[] pdfBytes = BuildStatementPdfBytes(
                        contractId,
                        customerName,
                        unitModel,
                        totalAmount,
                        remainingBalance,
                        cashierName,
                        scheduleGrid);

                    File.WriteAllBytes(sfd.FileName, pdfBytes);

                    if (MessageBox.Show("Receipt PDF saved successfully!\n\nDo you want to open the PDF now?",
                        "Official Statement of Account", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to generate PDF receipt: " + ex.Message, "PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static byte[] BuildStatementPdfBytes(
            int contractId,
            string customerName,
            string unitModel,
            decimal totalAmount,
            decimal remainingBalance,
            string cashierName,
            DataGridView scheduleGrid)
        {
            decimal totalPaid = totalAmount - remainingBalance;
            var pages = new List<StringBuilder>();
            StringBuilder current = new StringBuilder();
            pages.Add(current);

            double y = PageHeight - Margin;

            // Header banner
            DrawRect(current, Margin, y - 54, PageWidth - 2 * Margin, 54, "0.11 0.24 0.45", true);
            DrawText(current, "F2", 14, Margin + 14, y - 24, "COLLAINE REFRIGERATION & AIRCONDITIONING", "1 1 1");
            DrawText(current, "F1", 9, Margin + 14, y - 41, "Sales  *  Parts  *  Service  *  Installation", "0.86 0.92 1");
            y -= 74;

            // Document title
            DrawText(current, "F2", 13, Margin, y, "OFFICIAL STATEMENT OF ACCOUNT / INSTALLMENT LEDGER", "0.11 0.24 0.45");
            y -= 10;
            DrawLine(current, Margin, y, PageWidth - Margin, y, "0.75 0.80 0.88", 1.0);
            y -= 18;

            // Contract metadata (left) & financial summary box (right)
            double summaryX = 355;
            double summaryW = PageWidth - Margin - summaryX;
            DrawRect(current, summaryX, y - 72, summaryW, 84, "0.95 0.97 1", true);
            DrawRect(current, summaryX, y - 72, summaryW, 84, "0.78 0.84 0.92", false);

            DrawText(current, "F2", 9.5, Margin, y, "Contract ID:", "0.25 0.25 0.25");
            DrawText(current, "F1", 9.5, Margin + 82, y, "#" + contractId, "0 0 0");
            DrawText(current, "F2", 9.5, Margin, y - 16, "Customer:", "0.25 0.25 0.25");
            DrawText(current, "F1", 9.5, Margin + 82, y - 16, Truncate(customerName, 36), "0 0 0");
            DrawText(current, "F2", 9.5, Margin, y - 32, "Unit Model:", "0.25 0.25 0.25");
            DrawText(current, "F1", 9.5, Margin + 82, y - 32, Truncate(unitModel, 36), "0 0 0");
            DrawText(current, "F2", 9.5, Margin, y - 48, "Issued Date:", "0.25 0.25 0.25");
            DrawText(current, "F1", 9.5, Margin + 82, y - 48, DateTime.Now.ToString("MMM dd, yyyy HH:mm"), "0 0 0");
            DrawText(current, "F2", 9.5, Margin, y - 64, "Cashier / User:", "0.25 0.25 0.25");
            DrawText(current, "F1", 9.5, Margin + 82, y - 64, Truncate(cashierName, 36), "0 0 0");

            DrawText(current, "F2", 9.5, summaryX + 10, y - 4, "Total Amount:", "0.2 0.2 0.2");
            DrawText(current, "F2", 9.5, summaryX + 105, y - 4, FormatPhp(totalAmount), "0 0 0");
            DrawText(current, "F2", 9.5, summaryX + 10, y - 26, "Total Paid:", "0.08 0.50 0.24");
            DrawText(current, "F2", 9.5, summaryX + 105, y - 26, FormatPhp(totalPaid), "0.08 0.50 0.24");
            DrawText(current, "F2", 10, summaryX + 10, y - 50, "Balance Left:", "0.72 0.11 0.11");
            DrawText(current, "F2", 10, summaryX + 105, y - 50, FormatPhp(remainingBalance), "0.72 0.11 0.11");

            y -= 94;

            // Installment Schedule table
            if (scheduleGrid != null && scheduleGrid.Rows.Count > 0)
            {
                DrawText(current, "F2", 10.5, Margin, y, "Installment Payment Schedule", "0.11 0.24 0.45");
                y -= 14;

                double[] colX = { Margin, Margin + 40, Margin + 115, Margin + 195, Margin + 275, Margin + 350, Margin + 415 };
                double tableW = PageWidth - 2 * Margin;
                string[] headers = { "Mo.", "Due Date", "Amount Due", "Amount Paid", "Date Paid", "Status", "Remarks" };

                Action<StringBuilder, double> drawTableHeader = (sb, topY) =>
                {
                    DrawRect(sb, Margin, topY - 18, tableW, 18, "0.11 0.24 0.45", true);
                    for (int i = 0; i < headers.Length; i++)
                        DrawText(sb, "F2", 8.5, colX[i] + 4, topY - 13, headers[i], "1 1 1");
                };

                drawTableHeader(current, y);
                y -= 18;

                int rowIdx = 0;
                foreach (DataGridViewRow row in scheduleGrid.Rows)
                {
                    if (row.IsNewRow) continue;

                    if (y < Margin + 48)
                    {
                        DrawFooter(current, pages.Count);
                        current = new StringBuilder();
                        pages.Add(current);
                        y = PageHeight - Margin;
                        DrawText(current, "F2", 10, Margin, y, $"Contract #{contractId} - Installment Schedule (cont.)", "0.11 0.24 0.45");
                        y -= 16;
                        drawTableHeader(current, y);
                        y -= 18;
                    }

                    if (rowIdx % 2 == 1)
                        DrawRect(current, Margin, y - 16, tableW, 16, "0.96 0.97 0.99", true);
                    DrawLine(current, Margin, y - 16, Margin + tableW, y - 16, "0.88 0.90 0.94", 0.5);

                    string mo = GetCellText(row, "colMonth", "MonthNumber");
                    string dueDate = FormatDateCell(GetCellValue(row, "colDueDate", "DueDate"));
                    string amtDue = FormatMoneyCell(GetCellValue(row, "colAmountDue", "AmountDue"));
                    string amtPaid = FormatMoneyCell(GetCellValue(row, "colAmountPaid", "AmountPaid"));
                    string datePaid = FormatDateCell(GetCellValue(row, "colDatePaid", "DatePaid"));
                    string status = GetCellText(row, "colStatus", "Status");
                    string remarks = Truncate(GetCellText(row, "colRemarks", "Remarks"), 20);

                    string statusColor = status.Equals("PAID", StringComparison.OrdinalIgnoreCase)
                        ? "0.08 0.50 0.24"
                        : "0.72 0.11 0.11";

                    string[] vals = { mo, dueDate, amtDue, amtPaid, datePaid, status, remarks };
                    for (int i = 0; i < vals.Length; i++)
                    {
                        string color = i == 5 ? statusColor : "0.1 0.1 0.1";
                        string font = i == 5 ? "F2" : "F1";
                        DrawText(current, font, 8, colX[i] + 4, y - 11, vals[i], color);
                    }

                    y -= 16;
                    rowIdx++;
                }
            }

            DrawFooter(current, pages.Count);

            return AssemblePdf(pages);
        }

        private static void DrawFooter(StringBuilder sb, int pageNum)
        {
            DrawLine(sb, Margin, Margin + 18, PageWidth - Margin, Margin + 18, "0.80 0.84 0.90", 0.6);
            DrawText(sb, "F1", 8.5, Margin, Margin + 6, "Thank you for choosing COLLAINE RAC!", "0.35 0.35 0.35");
            DrawText(sb, "F1", 8.5, PageWidth - Margin - 45, Margin + 6, "Page " + pageNum, "0.35 0.35 0.35");
        }

        private static object GetCellValue(DataGridViewRow row, string colName, string propName)
        {
            if (row.DataGridView.Columns.Contains(colName))
                return row.Cells[colName].Value;
            if (row.DataGridView.Columns.Contains(propName))
                return row.Cells[propName].Value;
            return null;
        }

        private static string GetCellText(DataGridViewRow row, string colName, string propName)
        {
            object val = GetCellValue(row, colName, propName);
            return val == null || val == DBNull.Value ? "" : val.ToString();
        }

        private static string FormatDateCell(object val)
        {
            if (val == null || val == DBNull.Value) return "-";
            return DateTime.TryParse(val.ToString(), out DateTime dt) ? dt.ToString("MMM dd, yyyy") : val.ToString();
        }

        private static string FormatMoneyCell(object val)
        {
            if (val == null || val == DBNull.Value) return "PHP 0.00";
            return decimal.TryParse(val.ToString(), out decimal amt) ? FormatPhp(amt) : val.ToString();
        }

        private static string FormatPhp(decimal amount)
        {
            return "PHP " + amount.ToString("N2", CultureInfo.InvariantCulture);
        }

        private static string Truncate(string text, int maxLen)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Length <= maxLen ? text : text.Substring(0, maxLen - 3) + "...";
        }

        private static void DrawText(StringBuilder sb, string fontKey, double size, double x, double y, string text, string rgb)
        {
            sb.AppendFormat(
                CultureInfo.InvariantCulture,
                "BT {0} rg /{1} {2:0.##} Tf 1 0 0 1 {3:0.##} {4:0.##} Tm ({5}) Tj ET\n",
                rgb, fontKey, size, x, y, EscapePdfString(text));
        }

        private static void DrawRect(StringBuilder sb, double x, double y, double w, double h, string rgb, bool fill)
        {
            if (fill)
                sb.AppendFormat(CultureInfo.InvariantCulture, "{0} rg {1:0.##} {2:0.##} {3:0.##} {4:0.##} re f\n", rgb, x, y, w, h);
            else
                sb.AppendFormat(CultureInfo.InvariantCulture, "0.6 w {0} RG {1:0.##} {2:0.##} {3:0.##} {4:0.##} re S\n", rgb, x, y, w, h);
        }

        private static void DrawLine(StringBuilder sb, double x1, double y1, double x2, double y2, string rgb, double width)
        {
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0:0.##} w {1} RG {2:0.##} {3:0.##} m {4:0.##} {5:0.##} l S\n", width, rgb, x1, y1, x2, y2);
        }

        private static string EscapePdfString(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            // Replace Peso sign with PHP because built-in WinAnsi Helvetica lacks U+20B1
            string clean = input.Replace("₱", "PHP ");
            var sb = new StringBuilder(clean.Length);
            foreach (char ch in clean)
            {
                if (ch == '\\' || ch == '(' || ch == ')')
                    sb.Append('\\').Append(ch);
                else if (ch >= 32 && ch <= 126)
                    sb.Append(ch);
                else
                    sb.Append(' ');
            }
            return sb.ToString();
        }

        private static byte[] AssemblePdf(List<StringBuilder> pageContents)
        {
            // Object numbering:
            // 1 = Catalog, 2 = Pages, 3 = Font F1 (Helvetica), 4 = Font F2 (Helvetica-Bold)
            // For each page i: Page obj = 5 + i*2, Content obj = 6 + i*2
            int pageCount = pageContents.Count;
            int totalObjects = 4 + pageCount * 2;
            var offsets = new long[totalObjects + 1];

            using (var ms = new MemoryStream())
            {
                Encoding enc = Encoding.ASCII;
                Action<string> writeStr = s =>
                {
                    byte[] b = enc.GetBytes(s);
                    ms.Write(b, 0, b.Length);
                };

                writeStr("%PDF-1.4\n");

                // 1: Catalog
                offsets[1] = ms.Position;
                writeStr("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

                // 2: Pages
                var kids = new StringBuilder();
                for (int i = 0; i < pageCount; i++)
                    kids.Append(5 + i * 2).Append(" 0 R ");
                offsets[2] = ms.Position;
                writeStr($"2 0 obj\n<< /Type /Pages /Kids [ {kids}] /Count {pageCount} >>\nendobj\n");

                // 3 & 4: Fonts
                offsets[3] = ms.Position;
                writeStr("3 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n");
                offsets[4] = ms.Position;
                writeStr("4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>\nendobj\n");

                // Page & Content objects
                for (int i = 0; i < pageCount; i++)
                {
                    int pageObj = 5 + i * 2;
                    int contentObj = 6 + i * 2;
                    byte[] streamBytes = enc.GetBytes(pageContents[i].ToString());

                    offsets[pageObj] = ms.Position;
                    writeStr($"{pageObj} 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {contentObj} 0 R >>\nendobj\n");

                    offsets[contentObj] = ms.Position;
                    writeStr($"{contentObj} 0 obj\n<< /Length {streamBytes.Length} >>\nstream\n");
                    ms.Write(streamBytes, 0, streamBytes.Length);
                    writeStr("\nendstream\nendobj\n");
                }

                long xrefPos = ms.Position;
                writeStr($"xref\n0 {totalObjects + 1}\n");
                writeStr("0000000000 65535 f \n");
                for (int i = 1; i <= totalObjects; i++)
                    writeStr(offsets[i].ToString("0000000000", CultureInfo.InvariantCulture) + " 00000 n \n");

                writeStr($"trailer\n<< /Size {totalObjects + 1} /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF\n");
                return ms.ToArray();
            }
        }
    }
}

