using Microsoft.Win32;
using System.Globalization;
using System.IO;

namespace BulkRequest.App.Wpf.TableView
{
    public partial class ExportOptions
    {
        public string DefaultDirectory { get; set; } =
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        protected string FileDirectoryOrDefault =>
            Path.IsPathRooted(FilePath)
            ? Path.GetDirectoryName(FilePath) ?? DefaultDirectory
            : DefaultDirectory;

        protected string FileNameOrDefault =>
            string.IsNullOrWhiteSpace(FilePath)
            ? $"Output {DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss", CultureInfo.InvariantCulture)}"
            : Path.GetFileName(FilePath);

        protected SaveFileDialog? FilePathDialog { get; set; }

        private void SetDefaultFilePathDialog()
        {
            FilePathDialog ??= new()
            {
                DefaultExt = "csv",
                Filter = "Text data files|*.txt;*.csv;*xls;*xlsx|All files|*.*",
                Title = "Сохранение результата запроса"
            };
            FilePathDialog.InitialDirectory = FileDirectoryOrDefault;
            FilePathDialog.FileName = FileNameOrDefault;
        }
    }
}
