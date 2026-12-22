using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Data;

namespace BulkRequest.App.Wpf.TableView
{
    public static partial class TableViewerExtension
    {
        #region DataTable

        extension(DataColumn dataColumn)
        {
            public string GetCorrectMemberName()
            {
                return GetClearName(dataColumn.ColumnName);
            }
        }

        extension(DataColumnCollection columns)
        {
            public string ToString(char separator)
            {
                string outputString = "";

                foreach (DataColumn column in columns)
                {
                    outputString += column.ColumnName;
                    outputString += separator;
                }

                if (outputString.Length > 0)
                {
                    outputString = outputString[..^1];
                }

                return outputString;
            }
        }

        extension(DataRow row)
        {
            public string ToString(
                char separator,
                DataColumnCollection? columns = null)
            {
                string outputString = "";

                if (columns is null)
                {
                    int columnCount = row.Table is null
                        ? 0
                        : row.Table.Columns.Count;

                    for (int i = 0; i < columnCount; i++)
                    {
                        object item = row[i];
                        outputString = Append(outputString, item, separator);
                    }
                }
                else
                {
                    foreach (DataColumn column in columns)
                    {
                        string? propertyName = column.ColumnName;
                        object? item = row[propertyName];
                        outputString = Append(outputString, item, separator);
                    }
                }

                if (outputString.Length > 0)
                {
                    outputString = outputString[..^1];
                }

                return outputString;
            }
        }

        #endregion

        #region DataGrid и GridView

        extension(IEnumerable<DataGridColumn> columns)
        {
            public string ToString(char separator)
            {
                string outputString = "";

                foreach (DataGridColumn column in columns)
                {
                    outputString += column.Header;
                    outputString += separator;
                }

                if (outputString.Length > 0)
                {
                    outputString = outputString[..^1];
                }

                return outputString;
            }
        }

        extension(GridViewColumnCollection columns)
        {
            public string ToString(char separator)
            {
                string outputString = "";

                foreach (GridViewColumn column in columns)
                {
                    outputString += column.Header;
                    outputString += separator;
                }

                if (outputString.Length > 0)
                {
                    outputString = outputString[..^1];
                }

                return outputString;
            }
        }

        extension(DataRowView row)
        {
            public string ToString(char separator)
            {
                string outputString = "";

                int columnCount = row.DataView.Table is null
                    ? 0
                    : row.DataView.Table.Columns.Count;

                for (int i = 0; i < columnCount; i++)
                {
                    object item = row[i];
                    outputString = Append(outputString, item, separator);
                }

                if (outputString.Length > 0)
                {
                    outputString = outputString[..^1];
                }

                return outputString;
            }

            public string ToString(
                char separator,
                IEnumerable<DataGridColumn> columns)
            {
                if (columns is null)
                    return row.ToString(separator);

                string outputString = "";

                foreach (DataGridColumn column in columns)
                {
                    string? propertyName = "";
                    object? item = null;

                    if (column is DataGridBoundColumn boundColumn
                        && boundColumn.Binding is Binding binding)
                    {
                        propertyName = binding.Path.Path;
                    }
                    else
                    {
                        propertyName = GetClearName(column.Header.ToString() ?? "");
                    }

                    item = string.IsNullOrWhiteSpace(propertyName)
                        ? null
                        : row[propertyName];
                    outputString = Append(outputString, item, separator);
                }

                if (outputString.Length > 0)
                {
                    outputString = outputString[..^1];
                }

                return outputString;
            }

            public string ToString(
                char separator,
                IEnumerable<GridViewColumn> columns)
            {
                if (columns is null)
                    return row.ToString(separator);

                string outputString = "";

                foreach (GridViewColumn column in columns)
                {
                    string? propertyName = "";
                    object? item = null;

                    if (column.DisplayMemberBinding is Binding binding)
                    {
                        propertyName = binding.Path.Path;
                    }
                    else
                    {
                        propertyName = GetClearName(column.Header.ToString() ?? "");
                    }

                    item = string.IsNullOrWhiteSpace(propertyName)
                        ? null
                        : row[propertyName];
                    outputString = Append(outputString, item, separator);
                }

                if (outputString.Length > 0)
                {
                    outputString = outputString[..^1];
                }

                return outputString;
            }
        }

        #endregion

        public static string GetClearName(string originalName)
        {
            string sourceName = originalName.Trim();

            if (string.IsNullOrEmpty(sourceName))
            {
                return "";
            }

            string correctMemberName = IneligibleCharsRegex().Replace(sourceName, "_").Trim('_');
            correctMemberName = MultipleUnderscoreRegex().Replace(correctMemberName, "_");
            return correctMemberName;
        }

        private static string Append(
            string initialString,
            object? item,
            char separator)
        {
            initialString += item is not null
                ? item.ToString()
                : "";
            initialString += separator;
            return initialString;
        }

        [GeneratedRegex(@"[^\w\-]+")]
        private static partial Regex IneligibleCharsRegex();

        [GeneratedRegex(@"__+")]
        private static partial Regex MultipleUnderscoreRegex();
    }
}
