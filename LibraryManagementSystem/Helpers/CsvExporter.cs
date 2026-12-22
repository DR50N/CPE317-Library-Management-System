using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LibraryManagementSystem.Helpers
{
    /// <summary>
    /// Turns rows of text into a CSV file. It knows nothing about books or
    /// loans: the form decides what goes in the rows, this class only knows
    /// how to write them safely.
    /// </summary>
    public static class CsvExporter
    {
        public const string FILE_DIALOG_FILTER = "CSV file (*.csv)|*.csv";

        private const char SEPARATOR = ',';

        /// <summary>
        /// Writes every row as one line. The first row is normally the
        /// header. The file is saved as UTF-8 with a byte order mark,
        /// because without that mark Excel reads Turkish letters such as
        /// s-cedilla and g-breve as something else.
        /// </summary>
        public static void Save(string filePath, IList<string[]> rows)
        {
            if (string.IsNullOrWhiteSpace(filePath) ||
                !string.Equals(Path.GetExtension(filePath), ".csv", StringComparison.OrdinalIgnoreCase) ||
                Path.GetFileName(filePath).IndexOf(':') >= 0)
            {
                throw new ArgumentException("Choose a CSV file.");
            }

            string destination = Path.GetFullPath(filePath);
            string temporary = Path.Combine(Path.GetDirectoryName(destination), Path.GetRandomFileName());
            bool created = false;
            try
            {
                // Finish writing before replacing an existing report. A failed save must keep the old one.
                using (FileStream stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write))
                {
                    created = true;
                    using (StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(true)))
                    {
                        for (int i = 0; i < rows.Count; i++)
                        {
                            writer.WriteLine(BuildLine(rows[i]));
                        }
                    }
                }

                if (File.Exists(destination))
                {
                    File.Replace(temporary, destination, null);
                }
                else
                {
                    File.Move(temporary, destination);
                }
            }
            catch
            {
                if (created)
                {
                    File.Delete(temporary);
                }
                throw;
            }
        }

        private static string BuildLine(string[] fields)
        {
            StringBuilder line = new StringBuilder();

            for (int i = 0; i < fields.Length; i++)
            {
                if (i > 0)
                {
                    line.Append(SEPARATOR);
                }
                line.Append(Escape(fields[i]));
            }

            return line.ToString();
        }

        /// <summary>
        /// A book title such as "Design Patterns, Elements of Reusable Code"
        /// contains the separator itself. A field like that has to be wrapped
        /// in quotes, and any quote already inside it has to be doubled, or
        /// the one value would be read back as two columns.
        /// </summary>
        private static string Escape(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            // Quoting alone does not stop spreadsheets interpreting a field as a formula.
            string firstText = value.TrimStart();
            if ((firstText.Length > 0 && "=+-@＝＋－＠".IndexOf(firstText[0]) >= 0) ||
                value[0] == '\t' || value[0] == '\r' || value[0] == '\n')
            {
                value = "\t" + value;
            }

            bool needsQuotes =
                value.IndexOf(SEPARATOR) >= 0 ||
                value.IndexOf(';') >= 0 ||
                value.IndexOf('\t') >= 0 ||
                value.IndexOf('"') >= 0 ||
                value.IndexOf('\n') >= 0 ||
                value.IndexOf('\r') >= 0 ||
                value != value.Trim();

            if (!needsQuotes)
            {
                return value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
