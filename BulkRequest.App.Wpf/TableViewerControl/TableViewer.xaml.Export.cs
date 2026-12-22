using BulkRequest.App.Wpf.TableViewerControl;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace BulkRequest.App.Wpf
{
    public partial class TableViewer
    {
        [Browsable(true)]
        [Category("Config")]
        public ExportOptions ExportSettings { get; private set; }

        public void ResetExportSettings()
        {
            ExportSettings = new();
        }

        private void Export()
        {
            ExportOptionsWindow exportWindow = new(ExportSettings, false)
            {
                Owner = Window.GetWindow(this)
            };
            exportWindow.ShowDialog();

            if (exportWindow.IsAccepted is not true)
            {
                ResultUnit?.Message = $"Сохранение результатов в файл отменено.{Environment.NewLine}";
                return;
            }

            if (!ExportSettings.CheckSettings())
            {
                ResultUnit?.Message = $"Не заданы обязательные параметры экспорта!{Environment.NewLine}";
                return;
            }

            try
            {
                string exportFilePath = ExportSettings.FilePath;
                using StreamWriter exportStreamWriter = new(
                    exportFilePath,
                    true);

                int exportedCount = ExportSettings.ColumnSetOption switch
                {
                    ColumnSet.All => ExportSourceTable(exportStreamWriter),
                    ColumnSet.Visible => ExportDataGrid(exportStreamWriter),
                    _ => 0
                };

                string logMessage = exportedCount >= 0
                ? $"В файл {Path.GetFileName(exportFilePath)} записано строк {exportedCount}.{Environment.NewLine}"
                : $"Файл {Path.GetFileName(exportFilePath)} не был сохранён.{Environment.NewLine}";
                ResultUnit?.Message = logMessage;
            }
            catch (Exception ex)
            {
                ResultUnit?.Message = "При выгрузке результатов запроса возникло исключение: " +
                    $"{Environment.NewLine}{ex.Message}{Environment.NewLine}";
            }
        }

        private int ExportSourceTable(StreamWriter exportStreamWriter)
        {
            if (ExportSettings.ColumnSetOption is not ColumnSet.All)
                return -1;

            DataColumnCollection sourceTableColumns = SourceTable.Columns;
            int exportedRowCount = 0;

            if (ExportSettings.WithHeaders)
            {
                exportStreamWriter.WriteLine(sourceTableColumns.ToString(';'));
            }

            foreach (DataRow row in SourceTable.Rows)
            {
                exportStreamWriter.WriteLine(row.ToString(
                    ';',
                    sourceTableColumns));
                exportedRowCount++;
            }

            return exportedRowCount;
        }

        private int ExportDataGrid(StreamWriter exportStreamWriter)
        {
            if (ExportSettings.ColumnSetOption is not ColumnSet.Visible)
                return -1;

            IEnumerable<DataGridColumn> dataGridColumns =
                _outputDataGrid.Columns
                .Where(col => col.Visibility is Visibility.Visible)
                .OrderBy(col => col.DisplayIndex);
            int exportedRowCount = 0;

            if (ExportSettings.WithHeaders)
            {
                exportStreamWriter.WriteLine(dataGridColumns.ToString(';'));
            }

            foreach (object item in _outputDataGrid.Items)
            {
                if (item is not DataRowView row)
                    continue;

                exportStreamWriter.WriteLine(row.ToString(
                    ';',
                    dataGridColumns));
                exportedRowCount++;
            }

            return exportedRowCount;
        }
    }
}
