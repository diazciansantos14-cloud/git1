using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;
using System.Windows.Forms;

namespace test1
{
    /// <summary>
    /// Exports a DataGridView's visible columns and rows to an OpenXML (.xlsx) workbook or UTF-8 CSV file.
    /// </summary>
    internal static class ExcelExportHelper
    {
        public static void ExportDataGridView(
            Form owner,
            DataGridView grid,
            string defaultFilePrefix,
            string sheetName,
            Func<DataGridViewColumn, DataGridViewCell, bool> highlightRedPredicate = null)
        {
            if (grid.Rows.Count == 0)
            {
                MessageBox.Show("There is no data to export.", "Export to Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Export to Excel";
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV (Comma delimited) (*.csv)|*.csv";
                sfd.FileName = $"{defaultFilePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (sfd.ShowDialog(owner) != DialogResult.OK)
                    return;

                try
                {
                    if (Path.GetExtension(sfd.FileName).Equals(".csv", StringComparison.OrdinalIgnoreCase))
                    {
                        ExportGridToCsv(grid, sfd.FileName);
                    }
                    else
                    {
                        ExportGridToXlsx(grid, sfd.FileName, sheetName, highlightRedPredicate);
                    }

                    if (MessageBox.Show("Export completed successfully!\n\nDo you want to open the file now?", "Export to Excel",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to export file: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static List<DataGridViewColumn> GetVisibleColumns(DataGridView grid)
        {
            var cols = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Visible) cols.Add(col);
            }
            cols.Sort((a, b) => a.DisplayIndex.CompareTo(b.DisplayIndex));
            return cols;
        }

        private static void ExportGridToCsv(DataGridView grid, string filePath)
        {
            var cols = GetVisibleColumns(grid);
            var sb = new StringBuilder();

            for (int i = 0; i < cols.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(EscapeCsv(cols[i].HeaderText));
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                for (int i = 0; i < cols.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    string text = row.Cells[cols[i].Index].FormattedValue?.ToString() ?? "";
                    sb.Append(EscapeCsv(text));
                }
                sb.AppendLine();
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        private static string EscapeCsv(string value)
        {
            if (value == null) return "";
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }

        private static void ExportGridToXlsx(
            DataGridView grid,
            string filePath,
            string sheetName,
            Func<DataGridViewColumn, DataGridViewCell, bool> highlightRedPredicate)
        {
            var cols = GetVisibleColumns(grid);
            double[] maxWidths = new double[cols.Count];
            for (int i = 0; i < cols.Count; i++)
                maxWidths[i] = Math.Max(12, (cols[i].HeaderText ?? "").Length + 4);

            var sheetSb = new StringBuilder();
            sheetSb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            sheetSb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");

            var rowsSb = new StringBuilder();
            rowsSb.Append("<row r=\"1\">");
            for (int c = 0; c < cols.Count; c++)
            {
                string colRef = GetExcelColumnName(c + 1) + "1";
                string header = SecurityElement.Escape(cols[c].HeaderText ?? "");
                rowsSb.Append($"<c r=\"{colRef}\" t=\"inlineStr\" s=\"1\"><is><t>{header}</t></is></c>");
            }
            rowsSb.Append("</row>");

            int excelRow = 2;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                rowsSb.Append($"<row r=\"{excelRow}\">");

                for (int c = 0; c < cols.Count; c++)
                {
                    DataGridViewColumn col = cols[c];
                    DataGridViewCell cell = row.Cells[col.Index];
                    object rawVal = cell.Value;
                    string colRef = GetExcelColumnName(c + 1) + excelRow;
                    string formatted = cell.FormattedValue?.ToString() ?? "";
                    maxWidths[c] = Math.Max(maxWidths[c], Math.Min(45, formatted.Length + 4));

                    bool highlightRed = highlightRedPredicate != null && highlightRedPredicate(col, cell);

                    if (!highlightRed && TryFormatNumericCell(col, rawVal, out string numericText, out bool isCurrency))
                    {
                        int numStyle = isCurrency ? 3 : 0;
                        rowsSb.Append($"<c r=\"{colRef}\" s=\"{numStyle}\"><v>{numericText}</v></c>");
                    }
                    else
                    {
                        int styleIdx = highlightRed ? 2 : 0;
                        string text = SecurityElement.Escape(formatted);
                        rowsSb.Append($"<c r=\"{colRef}\" t=\"inlineStr\" s=\"{styleIdx}\"><is><t>{text}</t></is></c>");
                    }
                }

                rowsSb.Append("</row>");
                excelRow++;
            }

            sheetSb.Append("<cols>");
            for (int c = 0; c < cols.Count; c++)
            {
                string w = maxWidths[c].ToString("0.0", CultureInfo.InvariantCulture);
                sheetSb.Append($"<col min=\"{c + 1}\" max=\"{c + 1}\" width=\"{w}\" customWidth=\"1\"/>");
            }
            sheetSb.Append("</cols>");
            sheetSb.Append("<sheetData>");
            sheetSb.Append(rowsSb);
            sheetSb.Append("</sheetData></worksheet>");

            string safeSheet = SanitizeSheetName(sheetName);

            string contentTypes = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">"
                + "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>"
                + "<Default Extension=\"xml\" ContentType=\"application/xml\"/>"
                + "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>"
                + "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>"
                + "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>"
                + "</Types>";

            string rootRels = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>"
                + "</Relationships>";

            string workbook = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">"
                + $"<sheets><sheet name=\"{SecurityElement.Escape(safeSheet)}\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>";

            string workbookRels = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>"
                + "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>"
                + "</Relationships>";

            string styles = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">"
                + "<numFmts count=\"1\"><numFmt numFmtId=\"164\" formatCode=\"&quot;₱&quot;#,##0.00\"/></numFmts>"
                + "<fonts count=\"3\">"
                + "<font><sz val=\"11\"/><name val=\"Calibri\"/></font>"
                + "<font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Calibri\"/></font>"
                + "<font><b/><sz val=\"11\"/><color rgb=\"FFFF0000\"/><name val=\"Calibri\"/></font>"
                + "</fonts>"
                + "<fills count=\"4\">"
                + "<fill><patternFill patternType=\"none\"/></fill>"
                + "<fill><patternFill patternType=\"gray125\"/></fill>"
                + "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF1C3D73\"/></patternFill></fill>"
                + "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFFFE4E1\"/></patternFill></fill>"
                + "</fills>"
                + "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>"
                + "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>"
                + "<cellXfs count=\"4\">"
                + "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>"
                + "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\"/>"
                + "<xf numFmtId=\"0\" fontId=\"2\" fillId=\"3\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\"/>"
                + "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>"
                + "</cellXfs>"
                + "</styleSheet>";

            if (File.Exists(filePath)) File.Delete(filePath);
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                WriteZipEntry(zip, "[Content_Types].xml", contentTypes);
                WriteZipEntry(zip, "_rels/.rels", rootRels);
                WriteZipEntry(zip, "xl/workbook.xml", workbook);
                WriteZipEntry(zip, "xl/_rels/workbook.xml.rels", workbookRels);
                WriteZipEntry(zip, "xl/styles.xml", styles);
                WriteZipEntry(zip, "xl/worksheets/sheet1.xml", sheetSb.ToString());
            }
        }

        private static bool TryFormatNumericCell(DataGridViewColumn col, object rawVal, out string numericText, out bool isCurrency)
        {
            numericText = null;
            isCurrency = (col.DefaultCellStyle?.Format ?? "").Contains("₱");

            if (rawVal == null || rawVal == DBNull.Value)
                return false;

            if (rawVal is int iVal) { numericText = iVal.ToString(CultureInfo.InvariantCulture); return true; }
            if (rawVal is long lVal) { numericText = lVal.ToString(CultureInfo.InvariantCulture); return true; }
            if (rawVal is decimal decVal) { numericText = decVal.ToString(CultureInfo.InvariantCulture); return true; }
            if (rawVal is double dVal) { numericText = dVal.ToString(CultureInfo.InvariantCulture); return true; }
            if (rawVal is float fVal) { numericText = fVal.ToString(CultureInfo.InvariantCulture); return true; }

            return false;
        }

        private static string SanitizeSheetName(string sheetName)
        {
            string s = string.IsNullOrWhiteSpace(sheetName) ? "Sheet1" : sheetName.Trim();
            foreach (char ch in new[] { '\\', '/', '?', '*', '[', ']', ':' })
                s = s.Replace(ch, ' ');
            return s.Length > 31 ? s.Substring(0, 31) : s;
        }

        private static void WriteZipEntry(ZipArchive zip, string entryName, string content)
        {
            ZipArchiveEntry entry = zip.CreateEntry(entryName, CompressionLevel.Optimal);
            using (StreamWriter writer = new StreamWriter(entry.Open(), new UTF8Encoding(false)))
            {
                writer.Write(content);
            }
        }

        private static string GetExcelColumnName(int columnNumber)
        {
            string name = "";
            while (columnNumber > 0)
            {
                int modulo = (columnNumber - 1) % 26;
                name = Convert.ToChar('A' + modulo) + name;
                columnNumber = (columnNumber - modulo) / 26;
            }
            return name;
        }
    }
}

