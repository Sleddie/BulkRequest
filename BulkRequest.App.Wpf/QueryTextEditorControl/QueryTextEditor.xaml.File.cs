using BulkRequest.App.Wpf.Preferences;
using Defement.Controls.Wpf.DialogControl;
using Defement.Controls.Wpf.DialogWindow;
using Defement.FilesAndDirectories;
using Microsoft.Win32;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows;

namespace BulkRequest.App.Wpf
{
    public partial class QueryTextEditor
    {
        private const string DefaultExtension = "sql";
        private const string DefaultFileDialogFilter = "Text files|*.txt;*.sql|All files|*.*";

        [Browsable(true)]
        [Category("Data")]
        public string? CurrentTextFilePath
        {
            get;
            set
            {
                bool fileNameChanged = field != value;
                field = value;
                UserPreferencesManager.UserSettings.LaunchArgs.QueryTextFile = field;
                CheckCurrentFilePath();

                if (fileNameChanged)
                {
                    OnTextFileNameChanged(this, new());
                }
            }
        }

        private bool IsCurrentFileNameEmpty =>
            string.IsNullOrWhiteSpace(CurrentTextFilePath);

        private string? CurrentFileDirectoryName => Path.GetDirectoryName(CurrentTextFilePath);

        private string? CurrentFileName => Path.GetFileName(CurrentTextFilePath);

        private bool IsSaved
        {
            get;
            set
            {
                field = value;
                _saveQueryTextChangedBlock.Visibility = value
                    ? Visibility.Collapsed
                    : Visibility.Visible;
            }
        } = true;

        public bool CheckIfFileSaved()
        {
            if (IsSaved)
                return true;

            ConfirmationWindow confirmationWindow = new()
            {
                Question = "Вы хотите сохранить текущий файл, прежде чем продолжить?",
                Caption = "Есть несохранённые изменения",
                WithCancelButton = true
            };
            confirmationWindow.ShowDialog();
            bool toContinue = confirmationWindow.Result is not ConfirmationStatus.Cancel;

            switch (confirmationWindow.Result)
            {
                case ConfirmationStatus.Yes:
                    SaveQueryFile(false);
                    toContinue = IsSaved;
                    break;
            }

            return toContinue;
        }

        public bool OpenAndReadQuery()
        {
            string readText = FileExplore.OpenAndReadText(CurrentTextFilePath);
            bool hasRead = !string.IsNullOrEmpty(readText);
            OriginalText = readText;
            IsSaved = hasRead;
            ScrollToFirstLine();
            return hasRead;
        }

        public void OpenQueryFile()
        {
            if (!CheckIfFileSaved())
                return;

            PromptFileToOpen();
            OpenAndReadQuery();
        }

        public bool SaveQuery()
        {
            if (IsCurrentFileNameEmpty)
            {
                return false;
            }

            File.WriteAllText(CurrentTextFilePath ?? "", OriginalText);
            IsSaved = File.Exists(CurrentTextFilePath);
            return IsSaved;
        }

        public void SaveQueryFile(bool asNewFile)
        {
            if (asNewFile || IsCurrentFileNameEmpty)
                PromptFileToSave();

            SaveQuery();
        }

        private void CheckCurrentFilePath()
        {
            bool isCurrentFilePathEmpty = IsCurrentFileNameEmpty;
            _saveQueryTextItem.IsEnabled = !isCurrentFilePathEmpty;
            _saveQueryTextLabel.Content = $"_Сохранить";

            if (!isCurrentFilePathEmpty)
            {
                _saveQueryTextLabel.Content += $" [{CurrentFileName}]";
            }
        }

        private bool PromptFileToOpen()
        {
            OpenFileDialog queryTextOpenFileDialog = new()
            {
                DefaultExt = CurrentFileName,
                InitialDirectory = CurrentFileDirectoryName,
                FileName = CurrentFileName,
                Filter = DefaultFileDialogFilter,
                Title = "Открытие текста запроса"
            };

            if (queryTextOpenFileDialog.ShowDialog() is false)
            {
                return false;
            }

            CurrentTextFilePath = queryTextOpenFileDialog.FileName;
            return !IsCurrentFileNameEmpty;
        }

        private bool PromptFileToSave()
        {
            SaveFileDialog queryTextSaveFileDialog = new()
            {
                DefaultExt = DefaultExtension,
                InitialDirectory = CurrentFileDirectoryName,
                FileName = CurrentFileName,
                Filter = DefaultFileDialogFilter,
                Title = "Сохранение текста запроса"
            };

            if (queryTextSaveFileDialog.ShowDialog() is false)
            {
                return false;
            }

            CurrentTextFilePath = queryTextSaveFileDialog.FileName;
            return !IsCurrentFileNameEmpty;
        }

        private string? PromptFileToSaveXaml()
        {
            SaveFileDialog queryTextSaveFileDialog = new()
            {
                DefaultExt = "xml",
                InitialDirectory = CurrentFileDirectoryName,
                Filter = "Text files|*.txt;*.xml|All files|*.*",
                Title = "Сохранение текста запроса в формате XML"
            };

            if (queryTextSaveFileDialog.ShowDialog() is false)
            {
                return null;
            }

            return queryTextSaveFileDialog.FileName;
        }

        private bool SaveQueryXaml(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return false;
            }

            using MemoryStream ms = new();
            OriginalTextRange.Save(ms, DataFormats.Xaml);
            ms.Position = 0;

            string textXaml = new StreamReader(ms, Encoding.UTF8).ReadToEnd();
            StringBuilder textXamlBuilder = new();

            foreach (char symbol in textXaml)
            {
                switch (symbol)
                {
                    case ' ':
                        textXamlBuilder.Append("[ ]");
                        break;
                    case '\t':
                        textXamlBuilder.Append("[TAB]");
                        break;
                    case '\r':
                        textXamlBuilder.Append("[RET]");
                        break;
                    case '\n':
                        textXamlBuilder.Append("[NEW]" + Environment.NewLine);
                        break;
                    case '\0':
                        textXamlBuilder.Append("[END]");
                        break;
                    case '\b':
                        textXamlBuilder.Append("[BKSPACE]");
                        break;
                    case '\u00a0':
                        textXamlBuilder.Append("[NBSP]");
                        break;
                    default:
                        textXamlBuilder.Append(symbol);
                        break;
                }
            }

            File.WriteAllText(fileName, textXamlBuilder.ToString());
            return File.Exists(fileName);
        }

        [Description("Происходит помле изменения имени файла запроса.")]
        public event RoutedEventHandler? TextFileNameChanged;

        [Description("Происходит после нажатия кнопки \"Чистый лист\".")]
        public event RoutedEventHandler? CreateQueryTextClick;

        [Description("Происходит после нажатия кнопки \"Открыть\".")]
        public event RoutedEventHandler? OpenQueryFileClick;

        [Description("Происходит после нажатия кнопки \"Сохранить\".")]
        public event RoutedEventHandler? UpdateQueryFileClick;

        [Description("Происходит после нажатия кнопки \"Сохранить как...\".")]
        public event RoutedEventHandler? SaveQueryNewFileClick;

        private void OnTextFileNameChanged(object sender, RoutedEventArgs e) =>
            TextFileNameChanged?.Invoke(sender, e);

        private void OnCreateQueryTextClick(object sender, RoutedEventArgs e) =>
            CreateQueryTextClick?.Invoke(sender, e);

        private void OnOpenQueryFileClick(object sender, RoutedEventArgs e) =>
            OpenQueryFileClick?.Invoke(sender, e);

        private void OnUpdateQueryFileClick(object sender, RoutedEventArgs e) =>
            UpdateQueryFileClick?.Invoke(sender, e);

        private void OnSaveQueryNewFileClick(object sender, RoutedEventArgs e) =>
            SaveQueryNewFileClick?.Invoke(sender, e);
    }
}
